using Domain.DomainErrors;
using Domain.Entities.Students;

namespace Application.UseCase.WhatsApp.Queries.GetMessagesByStudent;

public class GetMessagesByStudentQueryHandler 
    : IRequestHandler<GetMessagesByStudentQuery, ErrorOr<MessageHistoryResponse>>
{
    private readonly IWhatsAppMessageRepository _messageRepository;
    private readonly IStudentRepository _studentRepository;

    public GetMessagesByStudentQueryHandler(
        IWhatsAppMessageRepository messageRepository,
        IStudentRepository studentRepository)
    {
        _messageRepository = messageRepository;
        _studentRepository = studentRepository;
    }

    public async Task<ErrorOr<MessageHistoryResponse>> Handle(
        GetMessagesByStudentQuery request, 
        CancellationToken cancellationToken)
    {
        var studentId = new StudentId(request.StudentId);
        var student = await _studentRepository.GetById(studentId);

        if (student is null)
        {
            return Errors.Student.NotFound;
        }

        var messages = await _messageRepository.GetByStudentIdAsync(studentId, request.Limit);

        var messageResponses = messages.Select(m => new MessageResponse(
            m.Id.Value,
            m.MetaMessageId,
            m.PhoneNumber,
            m.Direction.ToString(),
            m.Type.ToString(),
            m.Content,
            m.TemplateName,
            m.Status.ToString(),
            m.ErrorCode,
            m.ErrorMessage,
            m.RetryCount,
            m.CreatedAt,
            m.SentAt,
            m.DeliveredAt,
            m.ReadAt
        )).ToList();

        return new MessageHistoryResponse(
            student.Id.Value,
            student.FullName,
            messageResponses.Count,
            messageResponses
        );
    }
}
