namespace Application.UseCase.CustomQuestions.Queries.GetById;

public record GetCustomQuestionByIdQuery(Guid Id) : IRequest<ErrorOr<CustomQuestionResponse>>;

public record CustomQuestionResponse(
    Guid Id,
    Guid BaseQuestionAnswerId,
    Guid? ProfessorId,
    string StatementCustom,
    bool IsDeleted
);
