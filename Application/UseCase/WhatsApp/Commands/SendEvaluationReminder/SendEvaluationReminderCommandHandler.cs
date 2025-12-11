using Application.Abstractions.Messaging;
using Domain.Abstractions;
using Domain.DomainErrors;
using Domain.Entities.Students;
using Domain.Entities.WhatsApp;
using Microsoft.Extensions.Logging;

namespace Application.UseCase.WhatsApp.Commands.SendEvaluationReminder;

/// <summary>
/// Handler para enviar recordatorios de evaluación por WhatsApp
/// </summary>
public sealed class SendEvaluationReminderCommandHandler
    : ICommandHandler<SendEvaluationReminderCommand, SendEvaluationReminderResponse>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IWhatsAppService _whatsAppService;
    private readonly IWhatsAppMessageRepository _messageRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<SendEvaluationReminderCommandHandler> _logger;

    private const string DefaultTemplateName = "evaluation_reminder_es";

    public SendEvaluationReminderCommandHandler(
        IStudentRepository studentRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        IWhatsAppService whatsAppService,
        IWhatsAppMessageRepository messageRepository,
        IUnitOfWork unitOfWork,
        ILogger<SendEvaluationReminderCommandHandler> logger)
    {
        _studentRepository = studentRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _whatsAppService = whatsAppService;
        _messageRepository = messageRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ErrorOr<SendEvaluationReminderResponse>> Handle(
        SendEvaluationReminderCommand request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Sending evaluation reminder to student {StudentId}", request.StudentId);

        // 1. Obtener estudiante
        var student = await _studentRepository.GetById(new StudentId(request.StudentId));
        if (student == null)
        {
            return Errors.WhatsApp.StudentNotFound;
        }

        // 2. Validar número de teléfono
        if (string.IsNullOrEmpty(student.PhoneNumber))
        {
            return Errors.WhatsApp.InvalidPhoneNumber;
        }

        // 3. Obtener sesión de evaluación si se especificó
        // Template: ¡Hola {1}! Estamos haciendo cambios reales en la Universidad...
        // {1} = Nombre estudiante, {2} = Nombre profesor, {3} = Nombre módulo, {4} = Nombre materia
        string professorName = "tu docente";
        string moduleName = "el módulo";
        string subjectName = "la materia";

        if (request.EvaluationSessionId.HasValue)
        {
            var session = await _evaluationSessionRepository.GetByIdAsync(
                new Domain.Entities.EvaluationSessions.EvaluationSessionId(request.EvaluationSessionId.Value),
                cancellationToken);

            if (session != null)
            {
                professorName = session.Professor?.FullName ?? professorName;
                moduleName = session.Module != null ? $"Módulo {session.Module.ModuleNumber}" : moduleName;
                subjectName = session.ModuleSubject?.Subject?.Name ?? subjectName;
            }
        }
        else
        {
            // Buscar la sesión pendiente del estudiante
            var pendingSession = await _evaluationSessionRepository.GetCurrentSessionForStudent(student.Id);
            if (pendingSession != null)
            {
                professorName = pendingSession.Professor?.FullName ?? professorName;
                moduleName = pendingSession.Module != null ? $"Módulo {pendingSession.Module.ModuleNumber}" : moduleName;
                subjectName = pendingSession.ModuleSubject?.Subject?.Name ?? subjectName;
            }
        }

        // 4. Preparar parámetros del template
        var parameters = new Dictionary<string, string>
        {
            { "1", student.FullName ?? "Estudiante" },
            { "2", professorName },
            { "3", moduleName },
            { "4", subjectName }
        };

        // 5. Enviar mensaje
        var sendResult = await _whatsAppService.SendTemplateMessageAsync(
            student.PhoneNumber,
            DefaultTemplateName,
            parameters,
            cancellationToken: cancellationToken);

        if (sendResult.IsError)
        {
            _logger.LogError(
                "Failed to send reminder to student {StudentId}: {Errors}",
                request.StudentId,
                string.Join(", ", sendResult.Errors.Select(e => e.Description)));

            // Guardar mensaje fallido
            var failedMessage = WhatsAppMessage.CreateOutbound(
                student.PhoneNumber,
                MessageType.Template,
                $"Recordatorio: {professorName} - {subjectName}",
                DefaultTemplateName,
                student.Id);
            failedMessage.MarkAsFailed("SEND_ERROR", sendResult.Errors.First().Description);
            _messageRepository.Add(failedMessage);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new SendEvaluationReminderResponse(
                Success: false,
                MessageId: null,
                PhoneNumber: student.PhoneNumber,
                ErrorMessage: sendResult.Errors.First().Description);
        }

        // 6. Guardar mensaje enviado
        var message = WhatsAppMessage.CreateOutbound(
            student.PhoneNumber,
            MessageType.Template,
            $"Recordatorio: {professorName} - {subjectName}",
            DefaultTemplateName,
            student.Id);
        message.MarkAsSent(sendResult.Value);
        _messageRepository.Add(message);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Reminder sent successfully to student {StudentId}, MessageId: {MessageId}",
            request.StudentId, sendResult.Value);

        return new SendEvaluationReminderResponse(
            Success: true,
            MessageId: sendResult.Value,
            PhoneNumber: student.PhoneNumber);
    }
}
