namespace Application.UseCase.CustomQuestionAnswers.Queries.GetById;

public record GetCustomQuestionAnswerByIdQuery(Guid Id) : IRequest<ErrorOr<CustomQuestionAnswerResponse>>;

public record CustomQuestionAnswerResponse(
    Guid Id,
    Guid EvaluationSessionId,
    Guid CustomQuestionId,
    string? StudentAnswer,
    bool IsDeleted
);
