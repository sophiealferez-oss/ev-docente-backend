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
using Domain.Entities.ModuleSubjects;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace WebAPI.Controllers;

/// <summary>
/// Controller de debug para diagnóstico de SubjectSummaries.
/// SOLO disponible en ambiente de desarrollo.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class SubjectSummaryDebugController : ControllerBase
{
    private readonly ICutSummaryRepository _cutSummaryRepository;
    private readonly ISubjectSummaryRepository _subjectSummaryRepository;
    private readonly ICutRepository _cutRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IWebHostEnvironment _environment;

    public SubjectSummaryDebugController(
        ICutSummaryRepository cutSummaryRepository,
        ISubjectSummaryRepository subjectSummaryRepository,
        ICutRepository cutRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        IWebHostEnvironment environment)
    {
        _cutSummaryRepository = cutSummaryRepository;
        _subjectSummaryRepository = subjectSummaryRepository;
        _cutRepository = cutRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _environment = environment;
    }

    [HttpGet("debug-modulesubject/{moduleSubjectId}")]
    public async Task<ActionResult> GetSubjectSummaryDebugInfo(
        Guid moduleSubjectId,
        CancellationToken cancellationToken = default)
    {
        // Only allow in Development environment
        if (!_environment.IsDevelopment())
        {
            return NotFound(new { error = "Este endpoint solo está disponible en ambiente de desarrollo." });
        }

        var moduleSubjectIdTyped = new ModuleSubjectId(moduleSubjectId);

        var allCutSummaries = _cutSummaryRepository.GetAll().ToList();
        var cutSummaries = allCutSummaries.Where(cs => cs.ModuleSubjectId.Value == moduleSubjectId).ToList();

        var cuts = await _cutRepository.GetByModuleSubjectIdAsync(moduleSubjectIdTyped, cancellationToken);

        var groupedInfo = new Dictionary<string, SubjectSummaryGroupedInfo>();

        foreach (var summary in cutSummaries)
        {
            var key = $"{summary.ProfessorId.Value}-{summary.ModuleId.Value}-{summary.ProgramId.Value}-{summary.PeriodId.Value}";

            if (!groupedInfo.ContainsKey(key))
            {
                groupedInfo[key] = new SubjectSummaryGroupedInfo
                {
                    ProfessorId = summary.ProfessorId.Value,
                    ModuleId = summary.ModuleId.Value,
                    ProgramId = summary.ProgramId.Value,
                    PeriodId = summary.PeriodId.Value,
                    CutSummaries = new List<CutSummary>(),
                    ExpectedCuts = new List<int> { 1, 2, 3 }
                };
            }

            groupedInfo[key].CutSummaries.Add(summary);
        }

        var result = new List<object>();

        foreach (var kvp in groupedInfo)
        {
            var professorId = new ProfessorId(kvp.Value.ProfessorId);
            var moduleId = new ModuleId(kvp.Value.ModuleId);
            var programId = new ProgramId(kvp.Value.ProgramId);
            var periodId = new PeriodId(kvp.Value.PeriodId);

            var subjectSummary = await _subjectSummaryRepository.GetBySubjectAndProfessorAsync(
                moduleSubjectIdTyped,
                professorId,
                moduleId,
                programId,
                periodId,
                cancellationToken);

            var cutSummaryIds = new List<Guid>();
            var cutNumbers = new List<int>();

            foreach (var cs in kvp.Value.CutSummaries)
            {
                cutSummaryIds.Add(cs.Id.Value);
                // Ensure Cut navigation property is loaded to access CutNumber
                var relatedCut = cuts?.FirstOrDefault(c => c.Id == cs.CutId);
                if (relatedCut != null)
                {
                    cutNumbers.Add(relatedCut.CutNumber);
                }
            }

            result.Add(new {
                ModuleSubjectId = moduleSubjectId,
                ProfessorId = kvp.Value.ProfessorId,
                ModuleId = kvp.Value.ModuleId,
                ProgramId = kvp.Value.ProgramId,
                PeriodId = kvp.Value.PeriodId,
                CutSummariesCount = kvp.Value.CutSummaries.Count,
                HasSubjectSummary = subjectSummary != null,
                SubjectSummaryId = subjectSummary?.Id.Value,
                CutSummaryIds = cutSummaryIds,
                CutNumbers = cutNumbers
            });
        }

        return Ok(new {
            ModuleSubjectId = moduleSubjectId,
            TotalCutSummaries = cutSummaries.Count,
            SummaryGroups = result
        });
    }

    private class SubjectSummaryGroupedInfo
    {
        public Guid ProfessorId { get; set; }
        public Guid ModuleId { get; set; }
        public Guid ProgramId { get; set; }
        public Guid PeriodId { get; set; }
        public List<CutSummary> CutSummaries { get; set; } = new List<CutSummary>();
        public List<int> ExpectedCuts { get; set; } = new List<int> { 1, 2, 3 };
    }
}
