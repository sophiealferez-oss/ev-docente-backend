namespace Application.UseCase.ModuleSubjects.Responses;

public record ModuleSubjectResponse(
    Guid Id,
    Guid SubjectId,
    string? SubjectName,
    Guid ModuleId,
    int SubjectNumber,
    bool IsDeleted
);