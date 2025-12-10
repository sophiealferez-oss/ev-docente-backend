using System;
using System.Linq;
using Application.Abstractions.Messaging;
using Domain.Abstractions;
using Domain.DomainErrors;
using Domain.Entities.CutSummaries;
using Domain.Entities.Cuts;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.ShiftSchedules;
using ErrorOr;
using MediatR;
using static Domain.Entities.EvaluationSessions.EvaluationSessionStatus;
using Domain.Entities.ModuleSubjects;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.SubjectSummaries;

namespace Application.UseCase.ShiftSchedules.Commands.Close;

public sealed class CloseShiftScheduleCommandHandler : IRequestHandler<CloseShiftScheduleCommand, ErrorOr<Success>>
{
    private readonly IShiftScheduleRepository _shiftScheduleRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly ICutRepository _cutRepository;
    private readonly ICutSummaryRepository _cutSummaryRepository;
    private readonly ISubjectSummaryRepository _subjectSummaryRepository;
    private readonly IOpenAIService _openAIService;
    private readonly IUnitOfWork _unitOfWork;

    public CloseShiftScheduleCommandHandler(
        IShiftScheduleRepository shiftScheduleRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        ICutRepository cutRepository,
        ICutSummaryRepository cutSummaryRepository,
        ISubjectSummaryRepository subjectSummaryRepository,
        IOpenAIService openAIService,
        IUnitOfWork unitOfWork)
    {
        _shiftScheduleRepository = shiftScheduleRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _cutRepository = cutRepository;
        _cutSummaryRepository = cutSummaryRepository;
        _subjectSummaryRepository = subjectSummaryRepository;
        _openAIService = openAIService;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Success>> Handle(CloseShiftScheduleCommand request, CancellationToken cancellationToken)
    {
        var schedule = await _shiftScheduleRepository.GetById(new ShiftScheduleId(request.ShiftScheduleId));

        if (schedule is null)
        {
            return Errors.ShiftSchedule.NotFound;
        }

        if (schedule.IsClosed)
        {
            return Errors.ShiftSchedule.AlreadyClosed;
        }

        var evaluationWindow = schedule.CalculateEvaluationWindow();

        if (evaluationWindow.EndUtc > DateTime.UtcNow)
        {
            return Errors.ShiftSchedule.NotFinished;
        }

        schedule.Close();

        var cut = schedule.Cut;
        cut.FinalizeCut();

        var summaryResult = await EnsureCutSummaryAsync(cut, cancellationToken);
        if (summaryResult.IsError)
        {
            return summaryResult.Errors;
        }

        await ActivateNextCutAsync(cut.ModuleSubjectId, cancellationToken);
        await TryGenerateSubjectSummaryAsync(cut.ModuleSubjectId, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success;
    }

    private async Task ActivateNextCutAsync(ModuleSubjectId moduleSubjectId, CancellationToken cancellationToken)
    {
        var cuts = await _cutRepository.GetByModuleSubjectIdAsync(moduleSubjectId, cancellationToken);
        if (cuts == null || !cuts.Any()) return;

        var closedCuts = cuts.Where(c => c.Status == CutStatuses.Closed).ToList();
        var pendingCuts = cuts.Where(c => c.Status == CutStatuses.Pending).ToList();

        var highestClosedCutNumber = closedCuts.Any() ? closedCuts.Max(c => c.CutNumber) : 0;
        var nextCutToActivate = pendingCuts
            .Where(c => c.CutNumber == highestClosedCutNumber + 1)
            .OrderBy(c => c.CutNumber)
            .FirstOrDefault();

        if (nextCutToActivate != null)
        {
            nextCutToActivate.Activate(DateTime.UtcNow, DateTime.UtcNow.AddDays(nextCutToActivate.DurationInDays));
        }
    }

    private async Task TryGenerateSubjectSummaryAsync(ModuleSubjectId moduleSubjectId, CancellationToken cancellationToken)
    {
        var cuts = await _cutRepository.GetByModuleSubjectIdAsync(moduleSubjectId, cancellationToken);
        if (cuts is not { Count: >= 3 }) return;

        var closedCuts = cuts.Where(c => c.Status == CutStatuses.Closed).ToList();
        if (closedCuts.Count < 3) return;

        var firstCut = closedCuts.First();
        var firstSessionResult = await _evaluationSessionRepository.GetByCutId(firstCut.Id, cancellationToken);
        var firstEvalSession = firstSessionResult.FirstOrDefault();
        if (firstEvalSession == null) return;

        var professorId = firstEvalSession.ProfessorId;
        var moduleId = firstEvalSession.ModuleId;
        var programId = firstEvalSession.ProgramId;
        var periodId = firstEvalSession.PeriodId;

        var existingSubjectSummary = await _subjectSummaryRepository.GetBySubjectAndProfessorAsync(
            moduleSubjectId, professorId, moduleId, programId, periodId, cancellationToken);
        if (existingSubjectSummary != null) return;

        var cutSummaries = await _cutSummaryRepository.GetByProfessorSubjectModuleProgramPeriodAsync(
            professorId, moduleSubjectId, moduleId, programId, periodId, cancellationToken);
        if (cutSummaries.Count != 3) return;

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
                    categoryScoresByCut[category.Key] = new Dictionary<int, decimal>();
                categoryScoresByCut[category.Key][i + 1] = category.Value;
            }
            combinedFeedback.Add(summary.SummaryValue);
        }

        var professorName = firstEvalSession.Professor?.FullName ?? "Unknown Professor";
        var subjectName = firstEvalSession.ModuleSubject?.Subject?.Name ?? "Unknown Subject";
        var programName = firstEvalSession.Program?.Name ?? "Unknown Program";
        var periodName = firstEvalSession.Period?.PeriodNumber.ToString() ?? "Unknown Period";

        var subjectSummaryResult = await _openAIService.GenerateSubjectSummary(
            periodName, subjectName, programName, professorName, finalAverageScore,
            totalEvaluationsSum, cutAverageScores, categoryScoresByCut, combinedFeedback, firstEvalSession.Id);

        if (subjectSummaryResult.IsError) return;

        var subjectSummary = SubjectSummary.Create(
            new SubjectSummaryId(Guid.NewGuid()), moduleSubjectId, professorId, moduleId, programId, periodId,
            orderedSummaries[0].Id, orderedSummaries[1].Id, orderedSummaries[2].Id,
            subjectSummaryResult.Value.Content, subjectSummaryResult.Value.TotalTokens);

        if (subjectSummary.IsError) return;
        _subjectSummaryRepository.Add(subjectSummary.Value);
    }

    private async Task<ErrorOr<Success>> EnsureCutSummaryAsync(Cut cut, CancellationToken cancellationToken)
    {
        var sessions = await _evaluationSessionRepository.GetByCutId(cut.Id, cancellationToken);
        if (!sessions.Any()) return Result.Success;

        var sessionsByContext = sessions
            .Where(s => s.StudentEnrollment != null && s.ProfessorSubject != null)
            .GroupBy(s => new { s.ProfessorId, s.ModuleSubjectId, s.ModuleId, s.ProgramId, s.PeriodId });

        foreach (var group in sessionsByContext)
        {
            var groupSessions = group.ToList();
            if (!groupSessions.Any(es => es.Status == Completed)) continue;

            var existingSummary = await _cutSummaryRepository.GetByCutAndProfessorAsync(
                cut.Id, group.Key.ProfessorId, group.Key.ModuleSubjectId,
                group.Key.ModuleId, group.Key.ProgramId, group.Key.PeriodId, cancellationToken);
            if (existingSummary != null) continue;

            var referenceSession = groupSessions.First();
            var completedSessions = groupSessions.Count(es => es.Status == Completed);
            var averageScore = CalculateOverallAverageScore(groupSessions);
            var averageScoresByCategory = CalculateAverageScoresByCategory(groupSessions);
            var commonFeedback = CollectCommonFeedback(groupSessions);
            
            var period = referenceSession.Period?.PeriodNumber.ToString() ?? "Unknown";
            var subject = referenceSession.ModuleSubject?.Subject?.Name ?? "Unknown";
            var program = referenceSession.Program?.Name ?? "Unknown";
            var professor = referenceSession.Professor?.FullName ?? "Unknown";

            var aiSummaryResult = await _openAIService.GenerateCutSummary(
                cut.CutNumber, period, subject, program, professor, averageScore,
                completedSessions, averageScoresByCategory, commonFeedback, referenceSession.Id);

            var summaryText = aiSummaryResult.IsError
                ? $"Corte {cut.CutNumber} finalizado. Error al generar resumen detallado."
                : aiSummaryResult.Value.Content;
            
            var summary = CutSummary.Create(
                new CutSummaryId(Guid.NewGuid()), cut.Id, group.Key.ProfessorId, group.Key.ModuleSubjectId,
                group.Key.ModuleId, group.Key.ProgramId, group.Key.PeriodId, summaryText, averageScore,
                completedSessions, averageScoresByCategory, aiSummaryResult.IsError ? 0 : aiSummaryResult.Value.TotalTokens);

            if (summary.IsError) return summary.Errors;
            _cutSummaryRepository.Add(summary.Value);
        }
        return Result.Success;
    }

    private Dictionary<string, decimal> CalculateAverageScoresByCategory(IEnumerable<EvaluationSession> sessions)
    {
        var scoresByCategory = new Dictionary<string, List<decimal>>();
        if (sessions == null) return new Dictionary<string, decimal>();

        foreach (var session in sessions)
        {
            if (session?.BaseQuestionAnswers == null) continue;
            foreach (var answer in session.BaseQuestionAnswers)
            {
                if (answer?.Score?.HasValue == true && !answer.IsDeleted && answer.BaseQuestion != null)
                {
                    var questionStatement = answer.BaseQuestion.StatementValue;
                    if (!scoresByCategory.ContainsKey(questionStatement))
                        scoresByCategory[questionStatement] = new List<decimal>();
                    scoresByCategory[questionStatement].Add(answer.Score.Value);
                }
            }
        }
        return scoresByCategory.ToDictionary(kvp => kvp.Key, kvp => Math.Round((decimal)kvp.Value.Average(), 2));
    }

    private List<string> CollectCommonFeedback(IEnumerable<EvaluationSession> sessions)
    {
        var feedbackList = new List<string>();
        if (sessions == null) return feedbackList;

        feedbackList.AddRange(sessions.SelectMany(s => s.BaseQuestionAnswers)
            .Where(a => !string.IsNullOrWhiteSpace(a?.StudentAnswerValue) && !a.IsDeleted)
            .Select(a => a.StudentAnswerValue));
        
        feedbackList.AddRange(sessions.SelectMany(s => s.CustomQuestionAnswers)
            .Where(a => !string.IsNullOrWhiteSpace(a?.StudentAnswerValue) && !a.IsDeleted)
            .Select(a => a.StudentAnswerValue));

        return feedbackList.Distinct().Take(10).ToList();
    }

    private decimal CalculateOverallAverageScore(IEnumerable<EvaluationSession> sessions)
    {
        if (sessions == null) return 0;
        var allScores = sessions
            .Where(s => s?.BaseQuestionAnswers != null)
            .SelectMany(s => s.BaseQuestionAnswers!)
            .Where(a => a?.Score?.HasValue == true && !a.IsDeleted)
            .Select(a => a.Score!.Value)
            .ToList();
        return allScores.Any() ? (decimal)Math.Round(allScores.Average(), 2) : 0;
    }
}
