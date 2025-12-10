using MediatR;
using ErrorOr;
using Domain.Entities.SubjectSummaries;
using Domain.Entities.CutSummaries;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.Cuts;
using Domain.Entities.Subjects;
using Domain.Entities.Professors;
using Domain.Entities.Modules;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Abstractions;
using Application.UseCase.SubjectSummaries.Commands;
using Domain.DomainErrors;
using Domain.Common.Results;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Domain.Entities.ModuleSubjects;

namespace Application.UseCase.SubjectSummaries.Handlers;

public class GenerateSubjectSummaryForSubjectCommandHandler : IRequestHandler<GenerateSubjectSummaryForSubjectCommand, ErrorOr<Success>>
{
    private readonly ICutSummaryRepository _cutSummaryRepository;
    private readonly ISubjectSummaryRepository _subjectSummaryRepository;
    private readonly ICutRepository _cutRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IProfessorRepository _professorRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly IProgramRepository _programRepository;
    private readonly IPeriodRepository _periodRepository;
    private readonly IOpenAIService _openAIService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GenerateSubjectSummaryForSubjectCommandHandler> _logger;
    private readonly IModuleSubjectRepository _moduleSubjectRepository;

    public GenerateSubjectSummaryForSubjectCommandHandler(
        ICutSummaryRepository cutSummaryRepository,
        ISubjectSummaryRepository subjectSummaryRepository,
        ICutRepository cutRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        IProfessorRepository professorRepository,
        IModuleRepository moduleRepository,
        IProgramRepository programRepository,
        IPeriodRepository periodRepository,
        IOpenAIService openAIService,
        IUnitOfWork unitOfWork,
        ILogger<GenerateSubjectSummaryForSubjectCommandHandler> logger,
        IModuleSubjectRepository moduleSubjectRepository)
    {
        _cutSummaryRepository = cutSummaryRepository;
        _subjectSummaryRepository = subjectSummaryRepository;
        _cutRepository = cutRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _professorRepository = professorRepository;
        _moduleRepository = moduleRepository;
        _programRepository = programRepository;
        _periodRepository = periodRepository;
        _openAIService = openAIService;
        _unitOfWork = unitOfWork;
        _logger = logger;
        _moduleSubjectRepository = moduleSubjectRepository;
    }

    public async Task<ErrorOr<Success>> Handle(GenerateSubjectSummaryForSubjectCommand request, CancellationToken cancellationToken)
    {
        var moduleSubjectId = new ModuleSubjectId(request.ModuleSubjectId);
        var professorId = new ProfessorId(request.ProfessorId);
        var moduleId = new ModuleId(request.ModuleId);
        var programId = new ProgramId(request.ProgramId);
        var periodId = new PeriodId(request.PeriodId);

        _logger.LogInformation("Attempting to generate SubjectSummary for ModuleSubjectId: {ModuleSubjectId}, ProfessorId: {ProfessorId}, PeriodId: {PeriodId}",
            moduleSubjectId.Value, professorId.Value, periodId.Value);

        var cuts = await _cutRepository.GetByModuleSubjectIdAsync(moduleSubjectId, cancellationToken);
        if (cuts is not { Count: 3 })
        {
            _logger.LogWarning("Insufficient cuts for ModuleSubjectId: {ModuleSubjectId}. Found: {CutCount}", moduleSubjectId.Value, cuts?.Count ?? 0);
            return Errors.Cut.NotFound;
        }

        var closedCuts = cuts.Where(c => c.Status == CutStatuses.Closed).ToList();
        if (closedCuts.Count < 3)
        {
            _logger.LogWarning("Not all cuts are closed for ModuleSubjectId: {ModuleSubjectId}. Closed: {ClosedCount}, Total: {TotalCount}",
                moduleSubjectId.Value, closedCuts.Count, cuts.Count);
            return Errors.Cut.NotFound;
        }

        var existingSubjectSummary = await _subjectSummaryRepository.GetBySubjectAndProfessorAsync(
            moduleSubjectId,
            professorId,
            moduleId,
            programId,
            periodId,
            cancellationToken);

        if (existingSubjectSummary != null)
        {
            _logger.LogWarning("SubjectSummary already exists for ModuleSubjectId: {ModuleSubjectId}, ProfessorId: {ProfessorId}, PeriodId: {PeriodId}",
                moduleSubjectId.Value, professorId.Value, periodId.Value);
            return Result.Success;
        }

        var cutSummaries = await _cutSummaryRepository.GetByProfessorSubjectModuleProgramPeriodAsync(
            professorId,
            moduleSubjectId,
            moduleId,
            programId,
            periodId,
            cancellationToken);

        if (cutSummaries.Count != 3)
        {
            _logger.LogWarning("Insufficient cut summaries found for ModuleSubjectId: {ModuleSubjectId}. Expected: 3, Found: {CutSummaryCount}",
                moduleSubjectId.Value, cutSummaries.Count);
            return Errors.CutSummary.NotFound;
        }

        var orderedSummaries = cutSummaries.OrderBy(cs => cs.CutId).ToList();

        var combinedFeedback = new List<string>();
        var finalAverageScore = cutSummaries.Average(cs => cs.AverageScore);
        var totalEvaluationsSum = cutSummaries.Sum(cs => cs.TotalEvaluations);
        var cutAverageScores = orderedSummaries.Select((cs, i) => new { CutNumber = i + 1, cs.AverageScore })
                                              .ToDictionary(x => x.CutNumber, x => x.AverageScore);

        var categoryScoresByCut = new Dictionary<string, Dictionary<int, decimal>>();
        for (var i = 0; i < orderedSummaries.Count; i++)
        {
            var summary = orderedSummaries[i];
            foreach (var category in summary.GetAverageScoresByCategory())
            {
                if (!categoryScoresByCut.ContainsKey(category.Key))
                {
                    categoryScoresByCut[category.Key] = new Dictionary<int, decimal>();
                }
                categoryScoresByCut[category.Key][i + 1] = category.Value;
            }
            combinedFeedback.Add(summary.SummaryValue);
        }

        var professor = await _professorRepository.GetById(professorId);
        var period = await _periodRepository.GetById(periodId);
        var moduleSubject = await _moduleSubjectRepository.GetByIdAsync(moduleSubjectId, cancellationToken);
        var program = await _programRepository.GetById(programId);

        var professorName = professor?.FullName ?? "Unknown Professor";
        var periodName = period?.PeriodNumber.ToString() ?? periodId.Value.ToString();
        var subjectName = moduleSubject?.Subject?.Name ?? "Unknown Subject";
        var programName = program?.Name ?? "Unknown Program";

        var exampleSession = await _evaluationSessionRepository.GetByCutId(orderedSummaries.First().CutId, cancellationToken)
                                                              .ContinueWith(t => t.Result.FirstOrDefault(), cancellationToken);
        if (exampleSession == null)
        {
            return Errors.EvaluationSession.NotFound;
        }

        var subjectSummaryResult = await _openAIService.GenerateSubjectSummary(
            periodName,
            subjectName,
            programName,
            professorName,
            finalAverageScore,
            totalEvaluationsSum,
            cutAverageScores,
            categoryScoresByCut,
            combinedFeedback,
            exampleSession.Id);

        if (subjectSummaryResult.IsError)
        {
            _logger.LogError("Error generating SubjectSummary from OpenAI Service: {Errors}", JsonSerializer.Serialize(subjectSummaryResult.Errors));
            return subjectSummaryResult.Errors;
        }

        var subjectSummary = SubjectSummary.Create(
            new SubjectSummaryId(Guid.NewGuid()),
            moduleSubjectId,
            professorId,
            moduleId,
            programId,
            periodId,
            orderedSummaries[0].Id,
            orderedSummaries[1].Id,
            orderedSummaries[2].Id,
            subjectSummaryResult.Value.Content,
            subjectSummaryResult.Value.TotalTokens);

        if (subjectSummary.IsError)
        {
            _logger.LogError("Error creating SubjectSummary entity: {Errors}", JsonSerializer.Serialize(subjectSummary.Errors));
            return subjectSummary.Errors;
        }

        _subjectSummaryRepository.Add(subjectSummary.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("SubjectSummary Id: {SubjectSummaryId} successfully added to repository and changes saved.",
            subjectSummary.Value.Id.Value);

        return Result.Success;
    }
}
