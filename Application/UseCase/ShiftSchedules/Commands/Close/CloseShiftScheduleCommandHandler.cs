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

        // Finalizar el corte que se está cerrando, sin importar su estado actual
        // Esto asegura que, si era activo, ahora esté cerrado
        cut.FinalizeCut();

        // Generar resumen para el corte que se está cerrando
        var summaryResult = await EnsureCutSummaryAsync(cut, cancellationToken);
        if (summaryResult.IsError)
        {
            return summaryResult.Errors;
        }

        // Activar el siguiente corte automáticamente si existe
        await ActivateNextCutAsync(cut.SubjectId, cancellationToken);

        // Check if all 3 cuts are now closed for this subject to generate subject summary
        await TryGenerateSubjectSummaryAsync(cut.SubjectId, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success;
    }

    /// <summary>
    /// Checks if all 3 cuts are closed for the given subject and automatically generates
    /// a subject summary if all conditions are met and no summary exists yet.
    /// </summary>
    /// <param name="subjectId">The ID of the subject</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Task</returns>

    private async Task ActivateNextCutAsync(Domain.Entities.Subjects.SubjectId subjectId, CancellationToken cancellationToken)
    {
        // Buscar todos los cortes de esta materia ordenados por número
        var cuts = await _cutRepository.GetBySubjectIdAsync(subjectId, cancellationToken);

        // Si no hay cortes, salir
        if (cuts == null || !cuts.Any())
        {
            return;
        }

        // Buscar cortes cerrados (finalizados) y pendientes
        var closedCuts = cuts.Where(c => c.Status == CutStatuses.Closed).ToList();
        var pendingCuts = cuts.Where(c => c.Status == CutStatuses.Pending).ToList();

        // Determinar cuál corte activar basado en los cortes ya cerrados
        int highestClosedCutNumber = closedCuts.Any() ? closedCuts.Max(c => c.CutNumber) : 0;
        var nextCutToActivate = pendingCuts
            .Where(c => c.CutNumber == highestClosedCutNumber + 1)
            .OrderBy(c => c.CutNumber)
            .FirstOrDefault();

        // Activar el siguiente corte pendiente después del último corte cerrado
        if (nextCutToActivate != null)
        {
            nextCutToActivate.Activate(DateTime.UtcNow, DateTime.UtcNow.AddDays(nextCutToActivate.DurationInDays));
        }
    }

    private async Task TryGenerateSubjectSummaryAsync(Domain.Entities.Subjects.SubjectId subjectId, CancellationToken cancellationToken)
    {
        // Get all cuts for this subject
        var cuts = await _cutRepository.GetBySubjectIdAsync(subjectId, cancellationToken);
        if (cuts == null || cuts.Count < 3)
        {
            // If there are less than 3 cuts for this subject, we can't generate a summary
            return;
        }

        // Check if all 3 cuts are closed
        var closedCuts = cuts.Where(c => c.Status == CutStatuses.Closed).ToList();
        if (closedCuts.Count < 3)
        {
            // If not all 3 cuts are closed, we can't generate a subject summary yet
            return;
        }

        // If all 3 cuts are closed, get all evaluation sessions for the subject to find
        // the professor, module, program, and period information
        // Get the first evaluation session to determine the professor, module, program, and period
        var firstCut = closedCuts[0]; // Take the first closed cut
        var firstSession = await _evaluationSessionRepository.GetByCutId(firstCut.Id, cancellationToken);

        if (firstSession == null || !firstSession.Any())
        {
            // If no sessions found for this cut, we can't generate a summary
            return;
        }

        // Use the information from the first session to determine the subject summary identifiers
        var firstEvalSession = firstSession.First();
        var professorId = firstEvalSession.ProfessorId;
        var moduleId = firstEvalSession.ModuleId;
        var programId = firstEvalSession.ProgramId;
        var periodId = firstEvalSession.PeriodId;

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
            // Subject summary already exists, no need to generate again
            return;
        }

        // Get all cut summaries for this subject, professor, etc.
        var cutSummaries = await _cutSummaryRepository.GetByProfessorSubjectModuleProgramPeriodAsync(
            professorId,
            subjectId,
            moduleId,
            programId,
            periodId,
            cancellationToken);

        // Verify we have all 3 cut summaries
        if (cutSummaries.Count != 3)
        {
            // We need exactly 3 cut summaries to generate a subject summary
            return;
        }

        // Aggregate data from the 3 cut summaries
        var combinedFeedback = new List<string>();
        decimal finalAverageScore = 0;
        int totalEvaluationsSum = 0;
        var cutAverageScores = new Dictionary<int, decimal>();
        var categoryScoresByCut = new Dictionary<string, Dictionary<int, decimal>>();

        // Get the cuts associated with these summaries to properly order by cut number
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
        finalAverageScore /= cutSummaries.Count; // Average of the three cuts

        // Generate Subject Summary using OpenAI Service
        var evaluationSessionId = firstEvalSession.Id; // Use the ID of the first evaluation session
        var professorName = firstEvalSession.Professor?.FullName ??
                           firstEvalSession.Professor?.Document ??
                           "Unknown Professor";

        var subjectSummaryResult = await _openAIService.GenerateSubjectSummary(
            periodId.Value.ToString(),
            subjectId.Value.ToString(),
            programId.Value.ToString(),
            professorName,
            finalAverageScore,
            totalEvaluationsSum,
            cutAverageScores,
            categoryScoresByCut,
            combinedFeedback, // This is a List<string> for evolution notes
            evaluationSessionId
        );

        if (subjectSummaryResult.IsError)
        {
            // If OpenAI call fails, we can't create the subject summary
            return;
        }

        // Create the subject summary with references to all 3 cut summaries
        var subjectSummary = Domain.Entities.SubjectSummaries.SubjectSummary.Create(
            new Domain.Entities.SubjectSummaries.SubjectSummaryId(Guid.NewGuid()),
            subjectId,
            professorId,
            moduleId,
            programId,
            periodId,
            cutSummaries[0].Id, // First cut summary ID
            cutSummaries[1].Id, // Second cut summary ID
            cutSummaries[2].Id, // Third cut summary ID
            subjectSummaryResult.Value.Content,
            subjectSummaryResult.Value.TotalTokens
        );

        if (subjectSummary.IsError)
        {
            // If there's an error creating the entity, return
            return;
        }

        _subjectSummaryRepository.Add(subjectSummary.Value);
    }

    private async Task<ErrorOr<Success>> EnsureCutSummaryAsync(Cut cut, CancellationToken cancellationToken)
    {
        var sessions = await _evaluationSessionRepository.GetByCutId(cut.Id, cancellationToken);
        if (!sessions.Any())
        {
            return Result.Success;
        }

        // Agrupar sesiones por contexto académico (profesor, materia, módulo, programa, periodo)
        var sessionsByContext = sessions
            .Where(s => s.StudentEnrollment != null && s.ProfessorSubject != null)
            .GroupBy(s => new
            {
                ProfessorId = s.ProfessorId,
                SubjectId = s.SubjectId,
                ModuleId = s.ModuleId,
                ProgramId = s.ProgramId,
                PeriodId = s.PeriodId
            })
            .ToList();

        // Procesar cada grupo de sesiones por contexto académico
        foreach (var group in sessionsByContext)
        {
            var groupSessions = group.ToList();

            // Solo procesar si hay sesiones completadas para este contexto
            var completedSessions = groupSessions.Count(es => es.Status == Completed);
            if (completedSessions == 0)
            {
                continue; // Saltar si no hay sesiones completadas para este contexto
            }

            // Verificar si ya existe un resumen para este contexto académico y corte
            var existingSummary = await _cutSummaryRepository.GetByCutAndProfessorAsync(
                cut.Id,
                group.Key.ProfessorId,
                group.Key.SubjectId,
                group.Key.ModuleId,
                group.Key.ProgramId,
                group.Key.PeriodId,
                cancellationToken);

            if (existingSummary is not null)
            {
                continue; // Saltar si ya existe un resumen para este contexto
            }

            var totalSessions = groupSessions.Count;
            var inProgressSessions = groupSessions.Count(es => es.Status == InProgress);

            // Usar la primera sesión del grupo como referencia para los datos contextuales
            var referenceSession = groupSessions.First();

            // Calculate average scores by category for this specific group
            var averageScoresByCategory = CalculateAverageScoresByCategory(groupSessions);

            // Collect common feedback from this specific group
            var commonFeedback = CollectCommonFeedback(groupSessions);

            // Calculate overall average score for this specific group
            decimal averageScore = CalculateOverallAverageScore(groupSessions);

            // Safely extract the required data for AI summary generation from the reference session
            var period = (referenceSession.StudentEnrollment?.Period?.PeriodNumber)?.ToString() ?? "Unknown";
            var subject = (referenceSession.StudentEnrollment?.Subject?.Name) ?? (referenceSession.StudentEnrollment?.Subject?.SubjectNumber)?.ToString() ?? "Unknown";
            var program = referenceSession.StudentEnrollment?.Program?.Name ?? "Unknown";
            var professor = referenceSession.ProfessorSubject?.Professor?.FullName ?? referenceSession.ProfessorSubject?.Professor?.Document ?? "Unknown";

            // Generate AI summary using the OpenAI service
            var aiSummaryResult = await _openAIService.GenerateCutSummary(
                cutNumber: cut.CutNumber,
                period: period,
                subject: subject,
                program: program,
                professor: professor,
                averageScore: averageScore,
                totalEvaluations: completedSessions, // Only completed sessions count for evaluations
                averageScoresByCategory: averageScoresByCategory,
                commonFeedback: commonFeedback,
                evaluationSessionId: referenceSession.Id
            );

            string summaryText;

            if (aiSummaryResult.IsError)
            {
                // Fallback to simple summary if AI generation fails
                summaryText = $"Corte {cut.CutNumber} finalizado el {DateTime.UtcNow:yyyy-MM-dd}. " +
                             $"Total sesiones: {totalSessions}, completadas: {completedSessions}, en progreso: {inProgressSessions}. " +
                             "Error al generar resumen detallado de IA.";
            }
            else
            {
                summaryText = aiSummaryResult.Value.Content;
            }

            // Crear el resumen con los IDs correctos obtenidos de las sesiones de evaluación del grupo
            var summaryResult = CutSummary.Create(
                new CutSummaryId(Guid.NewGuid()),
                cut.Id,
                group.Key.ProfessorId,
                group.Key.SubjectId,
                group.Key.ModuleId,
                group.Key.ProgramId,
                group.Key.PeriodId,
                summaryText,
                averageScore,                           // Added
                completedSessions,                      // Added (totalEvaluations)
                averageScoresByCategory,                // Added
                aiSummaryResult.IsError ? 0 : aiSummaryResult.Value.TotalTokens);

            if (summaryResult.IsError)
            {
                return summaryResult.Errors; // Return error for the specific summary
            }

            _cutSummaryRepository.Add(summaryResult.Value);
        }

        return Result.Success;
    }

    private Dictionary<string, decimal> CalculateAverageScoresByCategory(IEnumerable<EvaluationSession> sessions)
    {
        var scoresByCategory = new Dictionary<string, List<decimal>>();

        if (sessions == null) return new Dictionary<string, decimal>();

        foreach (var session in sessions)
        {
            if (session?.BaseQuestionAnswers != null)
            {
                foreach (var item in session.BaseQuestionAnswers)
                {
                    var answer = item;
                    if (answer != null)
                    {
                        try
                        {
                            if (answer.Score.HasValue &&
                                !answer.IsDeleted &&
                                answer.BaseQuestion != null &&
                                !string.IsNullOrEmpty(answer.BaseQuestion.StatementValue))
                            {
                                var questionStatement = answer.BaseQuestion.StatementValue;
                                if (!scoresByCategory.ContainsKey(questionStatement))
                                {
                                    scoresByCategory[questionStatement] = new List<decimal>();
                                }
                                scoresByCategory[questionStatement].Add(answer.Score.Value);
                            }
                        }
                        catch
                        {
                            // Ignorar errores con respuestas específicas y continuar con las demás
                            continue;
                        }
                    }
                }
            }
        }

        var averageScores = new Dictionary<string, decimal>();
        foreach (var category in scoresByCategory)
        {
            averageScores[category.Key] = Math.Round(category.Value.Average(), 2);
        }

        return averageScores;
    }

    private List<string> CollectCommonFeedback(IEnumerable<EvaluationSession> sessions)
    {
        var feedbackList = new List<string>();

        if (sessions == null) return feedbackList;

        foreach (var session in sessions)
        {
            // Collect feedback from base question answers
            if (session?.BaseQuestionAnswers != null)
            {
                foreach (var item in session.BaseQuestionAnswers)
                {
                    var answer = item;
                    if (answer != null)
                    {
                        try
                        {
                            if (!string.IsNullOrWhiteSpace(answer.StudentAnswerValue) &&
                                !answer.IsDeleted)
                            {
                                feedbackList.Add(answer.StudentAnswerValue);
                            }
                        }
                        catch
                        {
                            // Ignorar errores con respuestas específicas y continuar con las demás
                            continue;
                        }
                    }
                }
            }

            // Collect feedback from custom question answers
            if (session?.CustomQuestionAnswers != null)
            {
                foreach (var item in session.CustomQuestionAnswers)
                {
                    var answer = item;
                    if (answer != null)
                    {
                        try
                        {
                            if (!string.IsNullOrWhiteSpace(answer.StudentAnswerValue) &&
                                !answer.IsDeleted)
                            {
                                feedbackList.Add(answer.StudentAnswerValue);
                            }
                        }
                        catch
                        {
                            // Ignorar errores con respuestas específicas y continuar con las demás
                            continue;
                        }
                    }
                }
            }
        }

        // Return unique feedback, limiting to most common
        return feedbackList.Distinct().Take(10).ToList();
    }

    private decimal CalculateOverallAverageScore(IEnumerable<EvaluationSession> sessions)
    {
        var allScores = new List<decimal>();

        if (sessions == null) return 0;

        foreach (var session in sessions)
        {
            if (session?.BaseQuestionAnswers != null)
            {
                foreach (var item in session.BaseQuestionAnswers)
                {
                    var answer = item;
                    if (answer != null)
                    {
                        try
                        {
                            if (answer.Score.HasValue &&
                                !answer.IsDeleted &&
                                answer.BaseQuestion != null)
                            {
                                allScores.Add(answer.Score.Value);
                            }
                        }
                        catch
                        {
                            // Ignorar errores con respuestas específicas y continuar con las demás
                            continue;
                        }
                    }
                }
            }
        }

        return allScores.Any() ? Math.Round(allScores.Average(), 2) : 0;
    }
}


