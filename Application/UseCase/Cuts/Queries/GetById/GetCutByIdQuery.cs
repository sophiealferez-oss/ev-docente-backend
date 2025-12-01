namespace Application.UseCase.Cuts.Queries.GetById;

public record GetCutByIdQuery(Guid Id) : IRequest<ErrorOr<CutResponse>>;

public record CutResponse(
    Guid Id,
    Guid SubjectId,
    int CutNumber,
    bool IsDeleted
);
