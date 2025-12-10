namespace Application.UseCase.ProfessorSubjects.Queries.GetById;

public record GetProfessorSubjectByIdQuery(Guid Id) : IRequest<ErrorOr<ProfessorSubjectResponse>>;

public record ProfessorSubjectResponse(
    Guid Id,
    Guid ProfessorId,
    Guid ModuleSubjectId,
    bool IsDeleted
);
