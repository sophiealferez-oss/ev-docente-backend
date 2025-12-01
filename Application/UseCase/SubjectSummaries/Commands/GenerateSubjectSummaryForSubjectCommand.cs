using MediatR;
using ErrorOr;
using Domain.Entities.SubjectSummaries;

namespace Application.UseCase.SubjectSummaries.Commands;

public record GenerateSubjectSummaryForSubjectCommand(
    Guid SubjectId,
    Guid ProfessorId,
    Guid ModuleId,
    Guid ProgramId,
    Guid PeriodId
) : IRequest<ErrorOr<Success>>;