using MediatR;
using ErrorOr;
using Domain.Entities.CutSummaries;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.Professors;
using Domain.Entities.Subjects;
using Domain.Entities.Modules;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Entities.Cuts;
using Domain.Abstractions;
using Application.UseCase.CutSummaries.Commands;
using Domain.DomainErrors;
using Domain.Common.Results;
using Domain.Entities.SubjectSummaries;
using System.Text.Json; 
using Microsoft.Extensions.Logging;
using Domain.Entities.ModuleSubjects;

namespace Application.UseCase.CutSummaries.Handlers;

public class GenerateCutSummaryCommandHandler : IRequestHandler<GenerateCutSummaryCommand, ErrorOr<CutSummary>>
{
    private readonly IOpenAIService _openAIService;
    private readonly ICutSummaryRepository _cutSummaryRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly ISubjectSummaryRepository _subjectSummaryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GenerateCutSummaryCommandHandler> _logger; 

    public GenerateCutSummaryCommandHandler(
        IOpenAIService openAIService,
        ICutSummaryRepository cutSummaryRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        ISubjectSummaryRepository subjectSummaryRepository,
        IUnitOfWork unitOfWork,
        ILogger<GenerateCutSummaryCommandHandler> logger)
    {
        _openAIService = openAIService;
        _cutSummaryRepository = cutSummaryRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _subjectSummaryRepository = subjectSummaryRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ErrorOr<CutSummary>> Handle(GenerateCutSummaryCommand request, CancellationToken cancellationToken)
    {
        var existingSummary = await _cutSummaryRepository.GetByCutAndProfessorAsync(
            new CutId(request.CutId),
            request.ProfessorId,
            request.ModuleSubjectId,
            request.ModuleId,
            request.ProgramId,
            request.PeriodId,
            cancellationToken);

        if (existingSummary != null)
        {
            return Errors.CutSummary.AlreadyExists;
        }

        var evaluationSessionId = new EvaluationSessionId(Guid.NewGuid());
        var summaryResult = await _openAIService.GenerateCutSummary(
            request.CutNumber,
            request.Period,
            request.Subject,
            request.Program,
            request.Professor,
            request.AverageScore,
            request.TotalEvaluations,
            request.AverageScoresByCategory,
            request.CommonFeedback,
            evaluationSessionId
        );

        if (summaryResult.IsError)
        {
            return summaryResult.Errors;
        }

        var cutSummary = CutSummary.Create(
            new CutSummaryId(Guid.NewGuid()),
            new CutId(request.CutId),
            request.ProfessorId,
            request.ModuleSubjectId,
            request.ModuleId,
            request.ProgramId,
            request.PeriodId,
            summaryResult.Value.Content,
            request.AverageScore,
            request.TotalEvaluations,
            request.AverageScoresByCategory,
            summaryResult.Value.TotalTokens
        );

        if (cutSummary.IsError)
        {
            return cutSummary.Errors;
        }

        _cutSummaryRepository.Add(cutSummary.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await TryGenerateSubjectSummary(request.ProfessorId, request.ModuleSubjectId, request.ModuleId, request.ProgramId, request.PeriodId, evaluationSessionId, cancellationToken);

        return cutSummary.Value;
    }

    private async Task TryGenerateSubjectSummary(
        ProfessorId professorId,
        ModuleSubjectId moduleSubjectId,
        ModuleId moduleId,
        ProgramId programId,
        PeriodId periodId,
        EvaluationSessionId evaluationSessionId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Attempting to generate SubjectSummary for ProfessorId: {ProfessorId}, ModuleSubjectId: {ModuleSubjectId}, PeriodId: {PeriodId}", professorId.Value, moduleSubjectId.Value, periodId.Value);

        var cutSummaries = await _cutSummaryRepository.GetByProfessorSubjectModuleProgramPeriodAsync(
            professorId,
            moduleSubjectId,
            moduleId,
            programId,
            periodId,
            cancellationToken);

        _logger.LogInformation("Retrieved {CutSummariesCount} CutSummaries for ProfessorId: {ProfessorId}, ModuleSubjectId: {ModuleSubjectId}, PeriodId: {PeriodId}", cutSummaries.Count, professorId.Value, moduleSubjectId.Value, periodId.Value);

        if (cutSummaries.Count == 3)
        {
            _logger.LogInformation("Found 3 CutSummaries. Checking for existing SubjectSummary.");

            foreach (var cs in cutSummaries.OrderBy(cs => cs.CreatedAt))
            {
                _logger.LogInformation("CutSummary found: Id={CutSummaryId}, CutId={CutId}, CreatedAt={CreatedAt}", cs.Id.Value, cs.CutId.Value, cs.CreatedAt);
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
                _logger.LogWarning("SubjectSummary already exists for ProfessorId: {ProfessorId}, ModuleSubjectId: {ModuleSubjectId}, PeriodId: {PeriodId}. Skipping generation.", professorId.Value, moduleSubjectId.Value, periodId.Value);
                return;
            }

            _logger.LogInformation("No existing SubjectSummary found. Proceeding with generation.");

            var combinedFeedback = new List<string>();
            decimal finalAverageScore = 0;
            int totalEvaluationsSum = 0;
            var cutAverageScores = new Dictionary<int, decimal>();
            var categoryScoresByCut = new Dictionary<string, Dictionary<int, decimal>>();

            int currentCutNumber = 1;
            foreach (var summary in cutSummaries.OrderBy(cs => cs.CreatedAt))
            {
                _logger.LogInformation("Aggregating data from CutSummary Id: {CutSummaryId}, AverageScore: {AverageScore}, TotalEvaluations: {TotalEvaluations}", summary.Id.Value, summary.AverageScore, summary.TotalEvaluations);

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
            finalAverageScore /= cutSummaries.Count;

            _logger.LogInformation("Aggregated data: FinalAverageScore={FinalAverageScore}, TotalEvaluationsSum={TotalEvaluationsSum}, CutAverageScores={CutAverageScores}, CategoryScoresByCut={CategoryScoresByCut}", finalAverageScore, totalEvaluationsSum, JsonSerializer.Serialize(cutAverageScores), JsonSerializer.Serialize(categoryScoresByCut));

            var subjectSummaryResult = await _openAIService.GenerateSubjectSummary(
                periodId.Value.ToString(),
                moduleSubjectId.Value.ToString(),
                programId.Value.ToString(),
                professorId.Value.ToString(),
                finalAverageScore,
                totalEvaluationsSum,
                cutAverageScores,
                categoryScoresByCut,
                combinedFeedback,
                evaluationSessionId
            );

            if (subjectSummaryResult.IsError)
            {
                _logger.LogError("Error generating SubjectSummary from OpenAI Service: {Errors}", subjectSummaryResult.Errors.Select(e => e.Description));
                return;
            }
            _logger.LogInformation("SubjectSummary generated by OpenAI. Content Length: {Length}, TotalTokens: {Tokens}", subjectSummaryResult.Value.Content.Length, subjectSummaryResult.Value.TotalTokens);


            var subjectSummary = SubjectSummary.Create(
                new SubjectSummaryId(Guid.NewGuid()),
                moduleSubjectId,
                professorId,
                moduleId,
                programId,
                periodId,
                cutSummaries[0].Id,
                cutSummaries[1].Id,
                cutSummaries[2].Id,
                subjectSummaryResult.Value.Content,
                subjectSummaryResult.Value.TotalTokens
            );

            if (subjectSummary.IsError)
            {
                _logger.LogError("Error creating SubjectSummary entity: {Errors}", subjectSummary.Errors.Select(e => e.Description));
                return;
            }
            _logger.LogInformation("SubjectSummary entity created with Id: {SubjectSummaryId}", subjectSummary.Value.Id.Value);


            _subjectSummaryRepository.Add(subjectSummary.Value);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("SubjectSummary Id: {SubjectSummaryId} successfully added to repository and changes saved.", subjectSummary.Value.Id.Value);

        }
        else
        {
            _logger.LogInformation("Not enough CutSummaries ({CutSummariesCount}) to generate SubjectSummary for ProfessorId: {ProfessorId}, ModuleSubjectId: {ModuleSubjectId}, PeriodId: {PeriodId}", cutSummaries.Count, professorId.Value, moduleSubjectId.Value, periodId.Value);
        }
    }
}