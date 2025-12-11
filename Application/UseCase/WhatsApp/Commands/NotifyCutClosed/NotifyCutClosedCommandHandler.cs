using Application.Common.Services;
using Domain.DomainErrors;
using Domain.Entities.Cuts;
using Domain.Entities.WhatsApp;
using Microsoft.Extensions.Logging;

namespace Application.UseCase.WhatsApp.Commands.NotifyCutClosed;

public class NotifyCutClosedCommandHandler 
    : IRequestHandler<NotifyCutClosedCommand, ErrorOr<NotifyCutClosedResponse>>
{
    private readonly ICutRepository _cutRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IWhatsAppConversationRepository _conversationRepository;
    private readonly IWhatsAppService _whatsAppService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IWhatsAppTemplateOptions _templateOptions;
    private readonly ILogger<NotifyCutClosedCommandHandler> _logger;

    public NotifyCutClosedCommandHandler(
        ICutRepository cutRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        IWhatsAppConversationRepository conversationRepository,
        IWhatsAppService whatsAppService,
        IUnitOfWork unitOfWork,
        IWhatsAppTemplateOptions templateOptions,
        ILogger<NotifyCutClosedCommandHandler> logger)
    {
        _cutRepository = cutRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _conversationRepository = conversationRepository;
        _whatsAppService = whatsAppService;
        _unitOfWork = unitOfWork;
        _templateOptions = templateOptions;
        _logger = logger;
    }

    public async Task<ErrorOr<NotifyCutClosedResponse>> Handle(
        NotifyCutClosedCommand request, 
        CancellationToken cancellationToken)
    {
        // Obtener el corte
        var cutId = new CutId(request.CutId);
        var cut = await _cutRepository.GetById(cutId);

        if (cut is null)
        {
            return Errors.Cut.NotFound;
        }

        // Obtener todas las sesiones de evaluación del corte
        var sessions = await _evaluationSessionRepository.GetByCutId(cutId, cancellationToken);

        if (!sessions.Any())
        {
            _logger.LogWarning("No evaluation sessions found for cut {CutId}", request.CutId);
            return new NotifyCutClosedResponse(
                request.CutId,
                cut.CutNumber.ToString(),
                0, 0, 0, 0
            );
        }

        // Obtener estudiantes únicos con número de teléfono
        var studentsWithPhone = sessions
            .Where(s => s.Student?.PhoneNumber != null)
            .Select(s => new { 
                StudentId = s.StudentId, 
                PhoneNumber = s.Student!.PhoneNumber!, 
                StudentName = s.Student.FullName ?? "Estudiante"
            })
            .DistinctBy(s => s.StudentId)
            .ToList();

        _logger.LogInformation(
            "Found {StudentCount} students to notify for cut {CutId}",
            studentsWithPhone.Count, request.CutId);

        int notificationsSent = 0;
        int notificationsFailed = 0;
        int conversationsCompleted = 0;

        // Obtener nombre de materia y corte para el template
        var firstSession = sessions.FirstOrDefault();
        var subjectName = firstSession?.ModuleSubject?.Subject?.Name ?? "la materia";
        var cutName = $"Corte {cut.CutNumber}";

        foreach (var student in studentsWithPhone)
        {
            try
            {
                // Enviar notificación de cierre usando template
                var templateParams = new Dictionary<string, string>
                {
                    { "1", student.StudentName },
                    { "2", cutName },
                    { "3", subjectName }
                };

                var sendResult = await _whatsAppService.SendTemplateMessageAsync(
                    student.PhoneNumber,
                    _templateOptions.CutClosed,
                    templateParams);

                if (sendResult.IsError)
                {
                    _logger.LogWarning(
                        "Failed to send cut closed notification to {PhoneNumber}: {Error}",
                        student.PhoneNumber,
                        string.Join(", ", sendResult.Errors.Select(e => e.Description)));
                    notificationsFailed++;
                }
                else
                {
                    notificationsSent++;
                    _logger.LogDebug(
                        "Sent cut closed notification to {PhoneNumber}",
                        student.PhoneNumber);
                }

                // Marcar conversación como completada si existe
                var conversation = await _conversationRepository.GetByPhoneNumberAsync(student.PhoneNumber);
                if (conversation != null && 
                    conversation.CurrentEvaluationSessionId != null &&
                    sessions.Any(s => s.Id == conversation.CurrentEvaluationSessionId))
                {
                    conversation.Complete();
                    conversationsCompleted++;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error sending cut closed notification to {PhoneNumber}",
                    student.PhoneNumber);
                notificationsFailed++;
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Cut {CutId} closed notification complete. Sent: {Sent}, Failed: {Failed}, Conversations completed: {Completed}",
            request.CutId, notificationsSent, notificationsFailed, conversationsCompleted);

        return new NotifyCutClosedResponse(
            request.CutId,
            cutName,
            studentsWithPhone.Count,
            notificationsSent,
            notificationsFailed,
            conversationsCompleted
        );
    }
}
