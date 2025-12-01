
namespace Application.UseCase.BaseQuestions.Queries.GetById;

public record GetBaseQuestionByIdQuery(Guid Id) : IRequest<ErrorOr<BaseQuestionResponse>>;

public record BaseQuestionResponse(
    Guid Id,
    string Statement,
    bool IsDeleted
);
