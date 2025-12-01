using Application.UseCase.SubjectSummaries.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Domain.Abstractions;
using Domain.Entities.CutSummaries;
using Domain.Entities.SubjectSummaries;
using Domain.Entities.Cuts;
using Domain.Entities.Subjects;
using Domain.Entities.Professors;
using Domain.Entities.Modules;
using Domain.Entities.Programs;
using Domain.Entities.Periods;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SubjectSummaryDebugController : ControllerBase
{
    private readonly ICutSummaryRepository _cutSummaryRepository;
    private readonly ISubjectSummaryRepository _subjectSummaryRepository;
    private readonly ICutRepository _cutRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;

    public SubjectSummaryDebugController(
        ICutSummaryRepository cutSummaryRepository,
        ISubjectSummaryRepository subjectSummaryRepository,
        ICutRepository cutRepository,
        IEvaluationSessionRepository evaluationSessionRepository)
    {
        _cutSummaryRepository = cutSummaryRepository;
        _subjectSummaryRepository = subjectSummaryRepository;
        _cutRepository = cutRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
    }

    [HttpGet("debug-subject/{subjectId}")]
    public async Task<ActionResult> GetSubjectSummaryDebugInfo(
        Guid subjectId,
        CancellationToken cancellationToken = default)
    {
        var subjectSummaryId = new Domain.Entities.Subjects.SubjectId(subjectId);

        // Get all cut summaries from the database
        // Since there's no direct method to get by subject ID, we'll get all cut summaries
        // and filter by subject ID in memory
        var allCutSummaries = _cutSummaryRepository.GetAll().ToList();
        var cutSummaries = allCutSummaries.Where(cs => cs.SubjectId.Value == subjectId).ToList();

        // Get all cuts for this subject
        var cuts = await _cutRepository.GetBySubjectIdAsync(subjectSummaryId, cancellationToken);

        // Group the information by professor, module, program, period combination
        var groupedInfo = new Dictionary<string, dynamic>();

        foreach (var summary in cutSummaries)
        {
            var key = $"{summary.ProfessorId.Value}-{summary.ModuleId.Value}-{summary.ProgramId.Value}-{summary.PeriodId.Value}";

            if (!groupedInfo.ContainsKey(key))
            {
                groupedInfo[key] = new {
                    professorId = summary.ProfessorId.Value,
                    moduleId = summary.ModuleId.Value,
                    programId = summary.ProgramId.Value,
                    periodId = summary.PeriodId.Value,
                    cutSummaries = new List<CutSummary>(),
                    expectedCuts = new List<int>() { 1, 2, 3 }
                };
            }

            groupedInfo[key].cutSummaries.Add(summary);
        }

        // Check for subject summaries that match these combinations
        var result = new List<object>();

        foreach (var kvp in groupedInfo)
        {
            var professorId = new Domain.Entities.Professors.ProfessorId(kvp.Value.professorId);
            var moduleId = new Domain.Entities.Modules.ModuleId(kvp.Value.moduleId);
            var programId = new Domain.Entities.Programs.ProgramId(kvp.Value.programId);
            var periodId = new Domain.Entities.Periods.PeriodId(kvp.Value.periodId);

            var subjectSummary = await _subjectSummaryRepository.GetBySubjectAndProfessorAsync(
                subjectSummaryId,
                professorId,
                moduleId,
                programId,
                periodId,
                cancellationToken);

            var cutSummaryIds = new List<Guid>();
            var cutNumbers = new List<int>();

            foreach (var cs in kvp.Value.cutSummaries)
            {
                cutSummaryIds.Add(cs.Id.Value);
                cutNumbers.Add(cs.Cut.CutNumber);
            }

            result.Add(new {
                subjectId = subjectId,
                professorId = kvp.Value.professorId,
                moduleId = kvp.Value.moduleId,
                programId = kvp.Value.programId,
                periodId = kvp.Value.periodId,
                cutSummariesCount = kvp.Value.cutSummaries.Count,
                hasSubjectSummary = subjectSummary != null,
                subjectSummaryId = subjectSummary?.Id.Value,
                cutSummaryIds = cutSummaryIds,
                cutNumbers = cutNumbers
            });
        }

        return Ok(new {
            subjectId = subjectId,
            totalCutSummaries = cutSummaries.Count,
            summaryGroups = result
        });
    }
}