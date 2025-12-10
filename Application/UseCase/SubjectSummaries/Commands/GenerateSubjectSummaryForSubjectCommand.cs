using MediatR;
using ErrorOr;
using Domain.Entities.SubjectSummaries;
using Domain.Entities.ModuleSubjects; // Added

namespace Application.UseCase.SubjectSummaries.Commands;

public record GenerateSubjectSummaryForSubjectCommand(
    Guid ModuleSubjectId,
    Guid ProfessorId,
    Guid ModuleId,
    Guid ProgramId,
    Guid PeriodId
) : IRequest<ErrorOr<Success>>;