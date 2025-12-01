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

namespace Application.UseCase.SubjectSummaries.Handlers;

public class GenerateSubjectSummaryForSubjectCommandHandler : IRequestHandler<GenerateSubjectSummaryForSubjectCommand, ErrorOr<Success>>
{
    private readonly ICutSummaryRepository _cutSummaryRepository;
    private readonly ISubjectSummaryRepository _subjectSummaryRepository;
    private readonly ICutRepository _cutRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly ISubjectRepository _subjectRepository;
    private readonly IProfessorRepository _professorRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly IProgramRepository _programRepository;
    private readonly IPeriodRepository _periodRepository;
    private readonly IOpenAIService _openAIService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GenerateSubjectSummaryForSubjectCommandHandler> _logger;

    public GenerateSubjectSummaryForSubjectCommandHandler(
        ICutSummaryRepository cutSummaryRepository,
        ISubjectSummaryRepository subjectSummaryRepository,
        ICutRepository cutRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        ISubjectRepository subjectRepository,
        IProfessorRepository professorRepository,
        IModuleRepository moduleRepository,
        IProgramRepository programRepository,
        IPeriodRepository periodRepository,
        IOpenAIService openAIService,
        IUnitOfWork unitOfWork,
        ILogger<GenerateSubjectSummaryForSubjectCommandHandler> logger)
    {
        _cutSummaryRepository = cutSummaryRepository;
        _subjectSummaryRepository = subjectSummaryRepository;
        _cutRepository = cutRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _subjectRepository = subjectRepository;
        _professorRepository = professorRepository;
        _moduleRepository = moduleRepository;
        _programRepository = programRepository;
        _periodRepository = periodRepository;
        _openAIService = openAIService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ErrorOr<Success>> Handle(GenerateSubjectSummaryForSubjectCommand request, CancellationToken cancellationToken)
    {
        var subjectId = new SubjectId(request.SubjectId);
        var professorId = new ProfessorId(request.ProfessorId);
        var moduleId = new ModuleId(request.ModuleId);
        var programId = new ProgramId(request.ProgramId);
        var periodId = new PeriodId(request.PeriodId);

        _logger.LogInformation("Attempting to generate SubjectSummary for SubjectId: {SubjectId}, ProfessorId: {ProfessorId}, PeriodId: {PeriodId}", 
            subjectId.Value, professorId.Value, periodId.Value);

        // Get all cuts for this subject
        var cuts = await _cutRepository.GetBySubjectIdAsync(subjectId, cancellationToken);
        if (cuts == null || cuts.Count < 3)
        {
            _logger.LogWarning("Insufficient cuts for SubjectId: {SubjectId}. Found: {CutCount}", subjectId.Value, cuts?.Count ?? 0);
            return Errors.Cut.NotFound; // Using existing error
        }

        // Check if all 3 cuts are closed
        var closedCuts = cuts.Where(c => c.Status == CutStatuses.Closed).ToList();
        if (closedCuts.Count < 3)
        {
            _logger.LogWarning("Not all cuts are closed for SubjectId: {SubjectId}. Closed: {ClosedCount}, Total: {TotalCount}",
                subjectId.Value, closedCuts.Count, cuts.Count);

            // List the status of each cut for debugging
            foreach (var cut in cuts)
            {
                _logger.LogInformation("Cut {CutNumber} Status: {Status}", cut.CutNumber, cut.Status);
            }

            return Errors.Cut.NotFound; // Using existing error
        }

        // Check if a subject summary already exists to avoid duplicates
        var existingSubjectSummary = await _subjectSummaryRepository.GetBySubjectAndProfessorAsync(
            subjectId,
            professorId,
            moduleId,
            programId,
            periodId,
            cancellationToken);

        if (existingSubjectSummary != null)
        {
            _logger.LogWarning("SubjectSummary already exists for SubjectId: {SubjectId}, ProfessorId: {ProfessorId}, PeriodId: {PeriodId}",
                subjectId.Value, professorId.Value, periodId.Value);
            return Result.Success; // Return success since the summary already exists
        }

        // Get all cut summaries for this subject, professor, etc.
        var cutSummaries = await _cutSummaryRepository.GetByProfessorSubjectModuleProgramPeriodAsync(
            professorId,
            subjectId,
            moduleId,
            programId,
            periodId,
            cancellationToken);

        _logger.LogInformation("Retrieved {CutSummaryCount} cut summaries for SubjectId: {SubjectId}", cutSummaries.Count, subjectId.Value);

        // Verify we have all 3 cut summaries
        if (cutSummaries.Count != 3)
        {
            _logger.LogWarning("Insufficient cut summaries found for SubjectId: {SubjectId}. Expected: 3, Found: {CutSummaryCount}", 
                subjectId.Value, cutSummaries.Count);
            
            // List the cut summaries that were found
            foreach (var summary in cutSummaries)
            {
                _logger.LogInformation("Found cut summary for CutId: {CutId}", summary.CutId.Value);
            }
            
            return Errors.CutSummary.NotFound; // Using existing error
        }

        // Order the cut summaries by their associated cut numbers
        var orderedSummaries = new List<(CutSummary summary, int cutNumber)>();
        foreach (var summary in cutSummaries)
        {
            var relatedCut = cuts.FirstOrDefault(c => c.Id == summary.CutId);
            if (relatedCut != null)
            {
                orderedSummaries.Add((summary, relatedCut.CutNumber));
            }
        }

        // Sort by cut number to ensure proper sequence
        orderedSummaries = orderedSummaries.OrderBy(x => x.cutNumber).ToList();

        // Aggregate data from the 3 cut summaries
        var combinedFeedback = new List<string>();
        decimal finalAverageScore = 0;
        int totalEvaluationsSum = 0;
        var cutAverageScores = new Dictionary<int, decimal>();
        var categoryScoresByCut = new Dictionary<string, Dictionary<int, decimal>>();

        int currentCutNumber = 1;
        foreach (var (summary, _) in orderedSummaries)
        {
            combinedFeedback.Add(summary.SummaryValue);
            finalAverageScore += summary.AverageScore;
            totalEvaluationsSum += summary.TotalEvaluations;
            cutAverageScores[currentCutNumber] = summary.AverageScore;

            foreach (var category in summary.GetAverageScoresByCategory())
            {
                if (!categoryScoresByCut.ContainsKey(category.Key))
                {
                    categoryScoresByCut[category.Key] = new Dictionary<int, decimal>();
                }
                categoryScoresByCut[category.Key][currentCutNumber] = category.Value;
            }
            currentCutNumber++;
        }
        finalAverageScore = cutSummaries.Count > 0 ? finalAverageScore / cutSummaries.Count : 0; // Average of the three cuts

        _logger.LogInformation("Aggregated data - FinalAverageScore: {FinalAverageScore}, TotalEvaluationsSum: {TotalEvaluationsSum}",
            finalAverageScore, totalEvaluationsSum);

        // Get the correct professor name using the professorId from the request
        var professor = await _professorRepository.GetById(professorId);
        var professorName = professor?.FullName ?? professor?.Document ?? "Unknown Professor";

        // Obtener los nombres reales en lugar de los IDs
        var period = await _periodRepository.GetById(periodId);
        var subject = await _subjectRepository.GetById(subjectId);
        var program = await _programRepository.GetById(programId);
        var module = await _moduleRepository.GetById(moduleId);

        var periodName = period?.PeriodNumber.ToString() ?? periodId.Value.ToString();
        var subjectName = subject?.Name ?? subjectId.Value.ToString();
        var programName = program?.Name ?? programId.Value.ToString();
        var moduleName = module?.ModuleNumber.ToString() ?? moduleId.Value.ToString();

        // Get evaluation sessions for the subject to get a valid session for the OpenAI service
        var firstCutSummary = cutSummaries.FirstOrDefault();
        if (firstCutSummary == null)
        {
            _logger.LogError("No cut summaries found for the subject.");
            return Errors.CutSummary.NotFound;
        }

        // Get evaluation sessions for the first cut to have a reference
        var exampleSessions = await _evaluationSessionRepository.GetByCutId(
            firstCutSummary.CutId,
            cancellationToken);
        var exampleSession = exampleSessions.FirstOrDefault();

        if (exampleSession == null)
        {
            _logger.LogError("Could not find any evaluation session for the first cut.");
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
            combinedFeedback, // This is a List<string> for evolution notes
            exampleSession.Id
        );

        if (subjectSummaryResult.IsError)
        {
            _logger.LogError("Error generating SubjectSummary from OpenAI Service: {Errors}", 
                JsonSerializer.Serialize(subjectSummaryResult.Errors));
            return subjectSummaryResult.Errors;
        }

        _logger.LogInformation("SubjectSummary generated by OpenAI. Content Length: {Length}, TotalTokens: {Tokens}", 
            subjectSummaryResult.Value.Content.Length, subjectSummaryResult.Value.TotalTokens);

        // Create the subject summary with references to all 3 cut summaries
        var subjectSummary = SubjectSummary.Create(
            new SubjectSummaryId(Guid.NewGuid()),
            subjectId,
            professorId,
            moduleId,
            programId,
            periodId,
            orderedSummaries[0].summary.Id, // First cut summary ID
            orderedSummaries[1].summary.Id, // Second cut summary ID
            orderedSummaries[2].summary.Id, // Third cut summary ID
            subjectSummaryResult.Value.Content,
            subjectSummaryResult.Value.TotalTokens
        );

        if (subjectSummary.IsError)
        {
            _logger.LogError("Error creating SubjectSummary entity: {Errors}", 
                JsonSerializer.Serialize(subjectSummary.Errors));
            return subjectSummary.Errors;
        }

        _subjectSummaryRepository.Add(subjectSummary.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("SubjectSummary Id: {SubjectSummaryId} successfully added to repository and changes saved.", 
            subjectSummary.Value.Id.Value);

        return Result.Success;
    }
}