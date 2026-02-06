using Domain.Abstractions;
using Domain.Entities.Professors;
using Domain.Entities.EvaluationSessions;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SentimentAnalysisController : BaseController
{
    private readonly IProfessorRepository _professorRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IBaseQuestionAnswerRepository _baseQuestionAnswerRepository;
    private readonly ICustomQuestionAnswerRepository _customQuestionAnswerRepository;
    private readonly IOpenAIService _openAIService;
    private readonly ILogger<SentimentAnalysisController> _logger;

    public SentimentAnalysisController(
        IProfessorRepository professorRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        IBaseQuestionAnswerRepository baseQuestionAnswerRepository,
        ICustomQuestionAnswerRepository customQuestionAnswerRepository,
        IOpenAIService openAIService,
        ILogger<SentimentAnalysisController> logger)
    {
        _professorRepository = professorRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _baseQuestionAnswerRepository = baseQuestionAnswerRepository;
        _customQuestionAnswerRepository = customQuestionAnswerRepository;
        _openAIService = openAIService;
        _logger = logger;
    }

    /// <summary>
    /// Analiza el sentimiento de las respuestas textuales para un profesor específico.
    /// </summary>
    [HttpPost("professor/{professorId:guid}")]
    public async Task<IActionResult> AnalyzeProfessorSentiment(Guid professorId)
    {
        var professor = await _professorRepository.GetById(new ProfessorId(professorId));
        if (professor == null)
            return NotFound(new { error = "Profesor no encontrado" });

        var sessions = await _evaluationSessionRepository.GetAll()
            .Where(s => s.ProfessorId == professor.Id && s.Status == EvaluationSessionStatus.Completed)
            .Include(s => s.ModuleSubject!)
                .ThenInclude(ms => ms.Subject)
            .ToListAsync();

        if (!sessions.Any())
            return NotFound(new { error = "No hay evaluaciones completadas para este profesor" });

        var sessionIdGuids = new HashSet<Guid>(sessions.Select(s => s.Id.Value));

        // Obtener respuestas textuales de BaseQuestionAnswers
        var baseAnswers = (await _baseQuestionAnswerRepository.GetAll().ToListAsync())
            .Where(a => sessionIdGuids.Contains(a.EvaluationSessionId.Value))
            .ToList();

        var textResponses = new List<string>();

        // Respuestas base con texto
        foreach (var a in baseAnswers)
        {
            var text = a.StudentAnswerValue;
            if (!string.IsNullOrWhiteSpace(text) && text.Trim().Length > 1)
            {
                var scoreInfo = a.Score != null ? $" [Puntaje: {a.Score.Value}/5]" : "";
                textResponses.Add($"{text.Trim()}{scoreInfo}");
            }
        }

        // Respuestas custom (preguntas de seguimiento IA)
        var customAnswers = (await _customQuestionAnswerRepository.GetAll().ToListAsync())
            .Where(a => sessionIdGuids.Contains(a.EvaluationSessionId.Value))
            .ToList();

        foreach (var a in customAnswers)
        {
            var text = a.StudentAnswerValue;
            if (!string.IsNullOrWhiteSpace(text) && text.Trim().Length > 1)
            {
                textResponses.Add(text.Trim());
            }
        }

        if (!textResponses.Any())
            return Ok(new
            {
                professorName = professor.FullName,
                totalTextResponses = 0,
                message = "No hay respuestas textuales para analizar"
            });

        // Limitar a las últimas 50 respuestas para no exceder tokens
        var responsesToAnalyze = textResponses.TakeLast(50).ToList();

        var avgScore = baseAnswers.Where(a => a.Score != null).Any()
            ? (decimal)baseAnswers.Where(a => a.Score != null).Average(a => a.Score!.Value)
            : 0m;

        var subjectName = sessions
            .Where(s => s.ModuleSubject?.Subject != null)
            .Select(s => s.ModuleSubject!.Subject.Name)
            .FirstOrDefault() ?? "General";

        var result = await _openAIService.AnalyzeSentimentBatch(
            professor.FullName ?? "Profesor",
            subjectName,
            responsesToAnalyze,
            avgScore);

        if (result.IsError)
            return BadRequest(new { error = result.Errors.First().Description });

        return Ok(new
        {
            professorId = professor.Id.Value,
            professorName = professor.FullName,
            totalTextResponses = textResponses.Count,
            analyzedResponses = responsesToAnalyze.Count,
            averageScore = Math.Round(avgScore, 2),
            subject = subjectName,
            sentimentAnalysis = result.Value
        });
    }

    /// <summary>
    /// Obtiene alertas de profesores con tendencias preocupantes.
    /// </summary>
    [HttpGet("alerts")]
    public async Task<IActionResult> GetAlerts(
        [FromQuery] decimal lowScoreThreshold = 2.5m,
        [FromQuery] int minEvaluations = 3)
    {
        var sessions = await _evaluationSessionRepository.GetAll()
            .Where(s => s.Status == EvaluationSessionStatus.Completed)
            .Include(s => s.Professor)
            .Include(s => s.ModuleSubject!)
                .ThenInclude(ms => ms.Subject)
            .ToListAsync();

        var professorGroups = sessions
            .Where(s => s.Professor != null && !s.Professor.IsDeleted)
            .GroupBy(s => s.ProfessorId)
            .ToList();

        var alerts = new List<object>();

        // Pre-load all answers for completed sessions to avoid N+1 and LINQ translation issues
        var allAlertSessionIds = new HashSet<Guid>(sessions.Select(s => s.Id.Value));
        var allAlertAnswers = (await _baseQuestionAnswerRepository.GetAll()
            .ToListAsync())
            .Where(a => a.Score != null && allAlertSessionIds.Contains(a.EvaluationSessionId.Value))
            .ToList();

        foreach (var pg in professorGroups)
        {
            var professor = pg.First().Professor!;
            var pgSessionIdSet = new HashSet<Guid>(pg.Select(s => s.Id.Value));

            var answers = allAlertAnswers
                .Where(a => pgSessionIdSet.Contains(a.EvaluationSessionId.Value))
                .ToList();

            if (answers.Count < minEvaluations) continue;

            var avgScore = (decimal)answers.Average(a => a.Score!.Value);

            if (avgScore > lowScoreThreshold) continue;

            var subjectNames = pg
                .Where(s => s.ModuleSubject?.Subject != null)
                .Select(s => s.ModuleSubject!.Subject.Name)
                .Distinct()
                .ToList();

            var alertLevel = avgScore < 2.0m ? "HIGH" : avgScore < lowScoreThreshold ? "MEDIUM" : "LOW";

            alerts.Add(new
            {
                professorId = professor.Id.Value,
                professorName = professor.FullName ?? "Sin nombre",
                email = professor.Email,
                averageScore = Math.Round(avgScore, 2),
                totalEvaluations = answers.Count,
                subjects = string.Join(", ", subjectNames),
                alertLevel,
                message = alertLevel == "HIGH"
                    ? $"Promedio critico ({avgScore:F2}/5). Requiere atención inmediata."
                    : $"Promedio bajo ({avgScore:F2}/5). Requiere seguimiento."
            });
        }

        var sorted = alerts
            .OrderBy(a => ((dynamic)a).averageScore)
            .ToList();

        return Ok(new
        {
            totalAlerts = sorted.Count,
            highAlerts = sorted.Count(a => ((dynamic)a).alertLevel == "HIGH"),
            mediumAlerts = sorted.Count(a => ((dynamic)a).alertLevel == "MEDIUM"),
            lowScoreThreshold,
            minEvaluations,
            alerts = sorted
        });
    }

    /// <summary>
    /// Obtiene tendencias de puntajes por profesor a lo largo del tiempo.
    /// </summary>
    [HttpGet("trends/{professorId:guid}")]
    public async Task<IActionResult> GetProfessorTrends(Guid professorId)
    {
        var professor = await _professorRepository.GetById(new ProfessorId(professorId));
        if (professor == null)
            return NotFound(new { error = "Profesor no encontrado" });

        var sessions = await _evaluationSessionRepository.GetAll()
            .Where(s => s.ProfessorId == professor.Id && s.Status == EvaluationSessionStatus.Completed)
            .Include(s => s.ModuleSubject!)
                .ThenInclude(ms => ms.Subject)
            .Include(s => s.ModuleSubject!)
                .ThenInclude(ms => ms.Module)
                    .ThenInclude(m => m.Period)
            .OrderBy(s => s.RegisteredAt)
            .ToListAsync();

        if (!sessions.Any())
            return NotFound(new { error = "No hay evaluaciones para este profesor" });

        var trendData = new List<object>();

        foreach (var session in sessions)
        {
            var answers = await _baseQuestionAnswerRepository.GetAll()
                .Where(a => a.EvaluationSessionId == session.Id && a.Score != null)
                .ToListAsync();

            if (!answers.Any()) continue;

            var avgScore = (decimal)answers.Average(a => a.Score!.Value);
            var subjectName = session.ModuleSubject?.Subject?.Name ?? "N/A";

            trendData.Add(new
            {
                date = session.RegisteredAt.ToString("yyyy-MM-dd"),
                averageScore = Math.Round(avgScore, 2),
                questionsAnswered = answers.Count,
                subject = subjectName
            });
        }

        // Calcular tendencia general
        var scores = trendData.Select(t => (decimal)((dynamic)t).averageScore).ToList();
        var trend = "STABLE";
        if (scores.Count >= 2)
        {
            var firstHalf = scores.Take(scores.Count / 2).Average();
            var secondHalf = scores.Skip(scores.Count / 2).Average();
            if (secondHalf - firstHalf > 0.3m) trend = "IMPROVING";
            else if (firstHalf - secondHalf > 0.3m) trend = "DECLINING";
        }

        return Ok(new
        {
            professorId = professor.Id.Value,
            professorName = professor.FullName,
            trend,
            dataPoints = trendData.Count,
            overallAverage = scores.Any() ? Math.Round(scores.Average(), 2) : 0,
            highestScore = scores.Any() ? scores.Max() : 0,
            lowestScore = scores.Any() ? scores.Min() : 0,
            trendData
        });
    }
}
