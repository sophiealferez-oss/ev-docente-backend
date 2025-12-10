namespace Application.UseCase.Subjects.Queries.GetById;

public record GetSubjectByIdQuery(Guid Id) : IRequest<ErrorOr<SubjectResponse>>;

public record SubjectResponse(
    Guid Id,
    Guid ModuleId,
    string? Name,
    bool IsDeleted
);
