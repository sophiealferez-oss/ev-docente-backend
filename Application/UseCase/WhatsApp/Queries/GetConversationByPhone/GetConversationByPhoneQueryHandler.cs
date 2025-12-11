using Domain.DomainErrors;

namespace Application.UseCase.WhatsApp.Queries.GetConversationByPhone;

public class GetConversationByPhoneQueryHandler 
    : IRequestHandler<GetConversationByPhoneQuery, ErrorOr<ConversationStateResponse>>
{
    private readonly IWhatsAppConversationRepository _conversationRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;

    public GetConversationByPhoneQueryHandler(
        IWhatsAppConversationRepository conversationRepository,
        IStudentRepository studentRepository,
        IEvaluationSessionRepository evaluationSessionRepository)
    {
        _conversationRepository = conversationRepository;
        _studentRepository = studentRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
    }

    public async Task<ErrorOr<ConversationStateResponse>> Handle(
        GetConversationByPhoneQuery request, 
        CancellationToken cancellationToken)
    {
        var conversation = await _conversationRepository.GetByPhoneNumberAsync(request.PhoneNumber);

        if (conversation is null)
        {
            return Errors.WhatsApp.ConversationNotFound;
        }

        // Obtener información del estudiante si existe
        string? studentName = null;
        if (conversation.StudentId is not null)
        {
            var student = await _studentRepository.GetById(conversation.StudentId);
            studentName = student?.FullName;
        }

        // Obtener información de la sesión de evaluación si existe
        string? professorName = null;
        string? subjectName = null;
        if (conversation.CurrentEvaluationSessionId is not null)
        {
            var session = await _evaluationSessionRepository.GetByIdAsync(
                conversation.CurrentEvaluationSessionId, 
                cancellationToken);
            
            professorName = session?.Professor?.FullName;
            subjectName = session?.ModuleSubject?.Subject?.Name;
        }

        var now = DateTime.UtcNow;

        return new ConversationStateResponse(
            conversation.Id.Value,
            conversation.PhoneNumber,
            conversation.State.ToString(),
            conversation.StudentId?.Value,
            studentName,
            conversation.CurrentEvaluationSessionId?.Value,
            professorName,
            subjectName,
            conversation.QuestionIndex,
            conversation.TotalQuestions,
            conversation.CurrentQuestionId,
            conversation.CurrentQuestionType,
            conversation.LastMessageAt,
            conversation.MetaWindowExpiresAt,
            conversation.EvaluationExpiresAt,
            conversation.CreatedAt,
            conversation.MetaWindowExpiresAt.HasValue && conversation.MetaWindowExpiresAt > now,
            conversation.EvaluationExpiresAt.HasValue && conversation.EvaluationExpiresAt > now
        );
    }
}
