using Application.Abstractions.Messaging;
using Domain.Abstractions;
using Domain.Entities.Cuts;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.WhatsApp;
using Microsoft.Extensions.Logging;

namespace Application.UseCase.WhatsApp.Commands.SendBulkReminders;

/// <summary>
/// Handler para enviar recordatorios masivos de evaluación por WhatsApp
/// </summary>
public sealed class SendBulkRemindersCommandHandler
    : ICommandHandler<SendBulkRemindersCommand, SendBulkRemindersResponse>
{
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly ICutRepository _cutRepository;
    private readonly IWhatsAppService _whatsAppService;
    private readonly IWhatsAppMessageRepository _messageRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<SendBulkRemindersCommandHandler> _logger;

    private const string DefaultTemplateName = "evaluation_reminder_es";
    private const int DefaultBatchSize = 100;
    private const int DefaultDelayMs = 1000;

    public SendBulkRemindersCommandHandler(
        IEvaluationSessionRepository evaluationSessionRepository,
        ICutRepository cutRepository,
        IWhatsAppService whatsAppService,
        IWhatsAppMessageRepository messageRepository,
        IUnitOfWork unitOfWork,
        ILogger<SendBulkRemindersCommandHandler> logger)
    {
        _evaluationSessionRepository = evaluationSessionRepository;
        _cutRepository = cutRepository;
        _whatsAppService = whatsAppService;
        _messageRepository = messageRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ErrorOr<SendBulkRemindersResponse>> Handle(
        SendBulkRemindersCommand request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Starting bulk reminder send. CutId: {CutId}, ShiftId: {ShiftId}, ModuleId: {ModuleId}",
            request.CutId, request.ShiftId, request.ModuleId);

        // 1. Obtener sesiones de evaluación pendientes según filtros
        IReadOnlyList<EvaluationSession> pendingSessions;

        if (request.CutId.HasValue)
        {
            pendingSessions = await _evaluationSessionRepository.GetByCutId(
                new CutId(request.CutId.Value),
                cancellationToken);
            
            // Filtrar solo las que están en estado Scheduled o InProgress
            pendingSessions = pendingSessions
                .Where(s => s.Status == EvaluationSessionStatus.Scheduled || 
                            s.Status == EvaluationSessionStatus.InProgress)
                .ToList();
        }
        else
        {
            // Obtener todas las sesiones programadas/en progreso
            pendingSessions = (await _evaluationSessionRepository.GetScheduledSessions())
                .Where(s => s.Status == EvaluationSessionStatus.Scheduled || 
                            s.Status == EvaluationSessionStatus.InProgress)
                .ToList();
        }

        // Aplicar filtros adicionales
        if (request.ShiftId.HasValue)
        {
            pendingSessions = pendingSessions
                .Where(s => s.StudentEnrollment?.StudentShift.ShiftId.Value == request.ShiftId.Value)
                .ToList();
        }

        if (request.ModuleId.HasValue)
        {
            pendingSessions = pendingSessions
                .Where(s => s.ModuleId.Value == request.ModuleId.Value)
                .ToList();
        }

        // Agrupar por estudiante (un estudiante puede tener múltiples sesiones)
        var studentsToNotify = pendingSessions
            .Where(s => s.Student != null && !string.IsNullOrEmpty(s.Student.PhoneNumber))
            .GroupBy(s => s.StudentId)
            .Select(g => new
            {
                Student = g.First().Student!,
                FirstSession = g.First()
            })
            .ToList();

        _logger.LogInformation("Found {Count} students to notify", studentsToNotify.Count);

        var successCount = 0;
        var failedCount = 0;
        var failedPhoneNumbers = new List<string>();

        var batchSize = request.BatchSize ?? DefaultBatchSize;
        var delayMs = request.DelayBetweenBatchesMs ?? DefaultDelayMs;

        // 2. Procesar en lotes
        for (var i = 0; i < studentsToNotify.Count; i += batchSize)
        {
            var batch = studentsToNotify.Skip(i).Take(batchSize).ToList();

            _logger.LogInformation(
                "Processing batch {BatchNumber}/{TotalBatches}",
                (i / batchSize) + 1,
                (int)Math.Ceiling((double)studentsToNotify.Count / batchSize));

            foreach (var item in batch)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    _logger.LogWarning("Bulk reminder cancelled by user");
                    break;
                }

                try
                {
                    // Template: ¡Hola {1}! Estamos haciendo cambios reales en la Universidad...
                    // {1} = Nombre estudiante, {2} = Nombre profesor, {3} = Nombre módulo, {4} = Nombre materia
                    var moduleName = item.FirstSession.Module != null 
                        ? $"Módulo {item.FirstSession.Module.ModuleNumber}" 
                        : "el módulo";
                    var subjectName = item.FirstSession.ModuleSubject?.Subject?.Name ?? "la materia";
                    
                    var parameters = new Dictionary<string, string>
                    {
                        { "1", item.Student.FullName ?? "Estudiante" },
                        { "2", item.FirstSession.Professor?.FullName ?? "tu docente" },
                        { "3", moduleName },
                        { "4", subjectName }
                    };

                    var sendResult = await _whatsAppService.SendTemplateMessageAsync(
                        item.Student.PhoneNumber,
                        DefaultTemplateName,
                        parameters,
                        cancellationToken: cancellationToken);

                    if (sendResult.IsError)
                    {
                        failedCount++;
                        failedPhoneNumbers.Add(item.Student.PhoneNumber);
                        _logger.LogWarning(
                            "Failed to send to {PhoneNumber}: {Error}",
                            item.Student.PhoneNumber,
                            sendResult.Errors.First().Description);
                    }
                    else
                    {
                        successCount++;
                        
                        // Guardar mensaje enviado
                        var message = WhatsAppMessage.CreateOutbound(
                            item.Student.PhoneNumber,
                            MessageType.Template,
                            $"Recordatorio bulk: {item.FirstSession.Professor?.FullName}",
                            DefaultTemplateName,
                            item.Student.Id,
                            item.FirstSession.Id);
                        message.MarkAsSent(sendResult.Value);
                        _messageRepository.Add(message);
                    }
                }
                catch (Exception ex)
                {
                    failedCount++;
                    failedPhoneNumbers.Add(item.Student.PhoneNumber);
                    _logger.LogError(ex, "Error sending to {PhoneNumber}", item.Student.PhoneNumber);
                }
            }

            // Guardar cambios del lote
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Delay entre lotes para respetar rate limits
            if (i + batchSize < studentsToNotify.Count)
            {
                await Task.Delay(delayMs, cancellationToken);
            }
        }

        _logger.LogInformation(
            "Bulk reminder completed. Total: {Total}, Success: {Success}, Failed: {Failed}",
            studentsToNotify.Count, successCount, failedCount);

        return new SendBulkRemindersResponse(
            TotalStudents: studentsToNotify.Count,
            SuccessCount: successCount,
            FailedCount: failedCount,
            FailedPhoneNumbers: failedPhoneNumbers);
    }
}
