using Domain.Abstractions;
using Domain.Entities.Professors;
using Domain.Entities.EvaluationSessions;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CongratulationsController : BaseController
{
    private readonly IProfessorRepository _professorRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IBaseQuestionAnswerRepository _baseQuestionAnswerRepository;
    private readonly IOpenAIService _openAIService;
    private readonly IEmailService _emailService;
    private readonly ILogger<CongratulationsController> _logger;

    public CongratulationsController(
        IProfessorRepository professorRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        IBaseQuestionAnswerRepository baseQuestionAnswerRepository,
        IOpenAIService openAIService,
        IEmailService emailService,
        ILogger<CongratulationsController> logger)
    {
        _professorRepository = professorRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _baseQuestionAnswerRepository = baseQuestionAnswerRepository;
        _openAIService = openAIService;
        _emailService = emailService;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene el ranking de profesores con sus promedios de evaluación.
    /// Usado para identificar los mejores profesores.
    /// </summary>
    [HttpGet("top-professors")]
    public async Task<IActionResult> GetTopProfessors(
        [FromQuery] decimal minScore = 4.0m,
        [FromQuery] int limit = 10)
    {
        var sessions = _evaluationSessionRepository.GetAll()
            .Where(s => s.Status == EvaluationSessionStatus.Completed)
            .Include(s => s.Professor)
            .Include(s => s.ModuleSubject!)
                .ThenInclude(ms => ms.Subject)
            .Include(s => s.ModuleSubject!)
                .ThenInclude(ms => ms.Module)
                    .ThenInclude(m => m.Period)
                        .ThenInclude(p => p.Program);

        var completedSessions = await sessions.ToListAsync();

        // Agrupar por profesor
        var professorGroups = completedSessions
            .Where(s => s.Professor != null && !s.Professor.IsDeleted)
            .GroupBy(s => s.ProfessorId)
            .Select(g =>
            {
                var professor = g.First().Professor!;
                var subjects = g
                    .Where(s => s.ModuleSubject?.Subject != null)
                    .Select(s => s.ModuleSubject!.Subject.Name)
                    .Distinct()
                    .ToList();
                var programs = g
                    .Where(s => s.ModuleSubject?.Module?.Period?.Program != null)
                    .Select(s => s.ModuleSubject!.Module.Period.Program.Name)
                    .Distinct()
                    .ToList();

                return new
                {
                    ProfessorId = professor.Id.Value,
                    ProfessorName = professor.FullName ?? "Sin nombre",
                    Email = professor.Email,
                    Document = professor.Document,
                    Subjects = subjects,
                    Programs = programs,
                    TotalEvaluations = g.Count(),
                    SessionIds = g.Select(s => s.Id.Value).ToList()
                };
            })
            .ToList();

        // Calcular promedios con BaseQuestionAnswers
        var rankings = new List<object>();

        // Pre-load all base question answers and filter client-side to avoid LINQ translation issues with strongly-typed IDs
        var allCompletedSessionIdSet = new HashSet<Guid>(completedSessions.Select(s => s.Id.Value));
        var allAnswers = (await _baseQuestionAnswerRepository.GetAll()
            .Include(a => a.BaseQuestion)
            .ToListAsync())
            .Where(a => a.Score != null && allCompletedSessionIdSet.Contains(a.EvaluationSessionId.Value))
            .ToList();

        foreach (var pg in professorGroups)
        {
            var sessionIdSet = new HashSet<Guid>(pg.SessionIds);
            var answers = allAnswers
                .Where(a => sessionIdSet.Contains(a.EvaluationSessionId.Value))
                .ToList();

            if (!answers.Any()) continue;

            var avgScore = (decimal)answers.Average(a => a.Score!.Value);

            if (avgScore >= minScore)
            {
                // Calcular promedios por tipo de pregunta
                var categoryScores = answers
                    .Where(a => a.BaseQuestion != null)
                    .GroupBy(a => a.BaseQuestion!.QuestionType.ToString())
                    .ToDictionary(
                        g => g.Key,
                        g => Math.Round((decimal)g.Average(a => a.Score!.Value), 2));

                rankings.Add(new
                {
                    pg.ProfessorId,
                    pg.ProfessorName,
                    pg.Email,
                    pg.Document,
                    AverageScore = Math.Round(avgScore, 2),
                    pg.TotalEvaluations,
                    Subjects = string.Join(", ", pg.Subjects),
                    Programs = string.Join(", ", pg.Programs),
                    CategoryScores = categoryScores,
                    HasEmail = !string.IsNullOrWhiteSpace(pg.Email)
                });
            }
        }

        var sorted = rankings
            .OrderByDescending(r => ((dynamic)r).AverageScore)
            .Take(limit)
            .ToList();

        return Ok(new
        {
            totalTopProfessors = sorted.Count,
            minScoreThreshold = minScore,
            professors = sorted
        });
    }

    /// <summary>
    /// Envía correos de felicitación generados por IA a los mejores profesores.
    /// </summary>
    [HttpPost("send")]
    public async Task<IActionResult> SendCongratulations([FromBody] SendCongratulationsRequest request)
    {
        var results = new List<object>();

        foreach (var professorId in request.ProfessorIds)
        {
            try
            {
                var professor = await _professorRepository.GetById(new ProfessorId(professorId));
                if (professor == null)
                {
                    results.Add(new { professorId, status = "error", message = "Profesor no encontrado" });
                    continue;
                }

                if (string.IsNullOrWhiteSpace(professor.Email))
                {
                    results.Add(new { professorId, professorName = professor.FullName, status = "skipped", message = "Sin correo electrónico" });
                    continue;
                }

                // Obtener datos del profesor para la felicitación
                var sessions = await _evaluationSessionRepository.GetAll()
                    .Where(s => s.ProfessorId == professor.Id && s.Status == EvaluationSessionStatus.Completed)
                    .Include(s => s.ModuleSubject!)
                        .ThenInclude(ms => ms.Subject)
                    .Include(s => s.ModuleSubject!)
                        .ThenInclude(ms => ms.Module)
                            .ThenInclude(m => m.Period)
                                .ThenInclude(p => p.Program)
                    .ToListAsync();

                if (!sessions.Any())
                {
                    results.Add(new { professorId, professorName = professor.FullName, status = "skipped", message = "Sin evaluaciones completadas" });
                    continue;
                }

                var sendSessionIdGuids = new HashSet<Guid>(sessions.Select(s => s.Id.Value));
                var answers = (await _baseQuestionAnswerRepository.GetAll()
                    .Include(a => a.BaseQuestion)
                    .ToListAsync())
                    .Where(a => a.Score != null && sendSessionIdGuids.Contains(a.EvaluationSessionId.Value))
                    .ToList();

                if (!answers.Any())
                {
                    results.Add(new { professorId, professorName = professor.FullName, status = "skipped", message = "Sin respuestas de evaluación" });
                    continue;
                }

                var avgScore = Math.Round((decimal)answers.Average(a => a.Score!.Value), 2);
                var subjectNames = string.Join(", ", sessions
                    .Where(s => s.ModuleSubject?.Subject != null)
                    .Select(s => s.ModuleSubject!.Subject.Name)
                    .Distinct());
                var programName = sessions
                    .Where(s => s.ModuleSubject?.Module?.Period?.Program != null)
                    .Select(s => s.ModuleSubject!.Module.Period.Program.Name)
                    .FirstOrDefault() ?? "Universitaria de Colombia";

                var categoryScores = answers
                    .Where(a => a.BaseQuestion != null)
                    .GroupBy(a => a.BaseQuestion!.QuestionType.ToString())
                    .ToDictionary(
                        g => g.Key,
                        g => Math.Round((decimal)g.Average(a => a.Score!.Value), 2));

                // Generar email con IA
                var emailResult = await _openAIService.GenerateCongratulationEmail(
                    professor.FullName ?? "Profesor",
                    avgScore,
                    sessions.Count,
                    subjectNames,
                    programName,
                    categoryScores);

                if (emailResult.IsError)
                {
                    results.Add(new { professorId, professorName = professor.FullName, status = "error", message = emailResult.Errors.First().Description });
                    continue;
                }

                // Enviar email
                var sendResult = await _emailService.SendEmailAsync(
                    professor.Email,
                    $"🏆 ¡Felicitaciones {professor.FullName}! - Reconocimiento por excelencia docente",
                    emailResult.Value);

                if (sendResult.IsError)
                {
                    results.Add(new { professorId, professorName = professor.FullName, status = "error", message = sendResult.Errors.First().Description });
                }
                else
                {
                    results.Add(new
                    {
                        professorId,
                        professorName = professor.FullName,
                        email = professor.Email,
                        averageScore = avgScore,
                        status = "sent",
                        message = "Correo de felicitación enviado exitosamente"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending congratulation to professor {ProfessorId}", professorId);
                results.Add(new { professorId, status = "error", message = ex.Message });
            }
        }

        var sentCount = results.Count(r => ((dynamic)r).status == "sent");

        return Ok(new
        {
            totalRequested = request.ProfessorIds.Count,
            totalSent = sentCount,
            totalSkipped = results.Count(r => ((dynamic)r).status == "skipped"),
            totalErrors = results.Count(r => ((dynamic)r).status == "error"),
            results
        });
    }

    /// <summary>
    /// Vista previa del email de felicitación generado por IA (sin enviar)
    /// </summary>
    [HttpPost("preview/{professorId:guid}")]
    public async Task<IActionResult> PreviewCongratulation(Guid professorId)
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
                        .ThenInclude(p => p.Program)
            .ToListAsync();

        if (!sessions.Any())
            return NotFound(new { error = "El profesor no tiene evaluaciones completadas" });

        var previewSessionIdGuids = new HashSet<Guid>(sessions.Select(s => s.Id.Value));
        var answers = (await _baseQuestionAnswerRepository.GetAll()
            .Include(a => a.BaseQuestion)
            .ToListAsync())
            .Where(a => a.Score != null && previewSessionIdGuids.Contains(a.EvaluationSessionId.Value))
            .ToList();

        var avgScore = answers.Any() ? Math.Round((decimal)answers.Average(a => a.Score!.Value), 2) : 0m;
        var subjectNames = string.Join(", ", sessions
            .Where(s => s.ModuleSubject?.Subject != null)
            .Select(s => s.ModuleSubject!.Subject.Name)
            .Distinct());
        var programName = sessions
            .Where(s => s.ModuleSubject?.Module?.Period?.Program != null)
            .Select(s => s.ModuleSubject!.Module.Period.Program.Name)
            .FirstOrDefault() ?? "Universitaria de Colombia";

        var categoryScores = answers
            .Where(a => a.BaseQuestion != null)
            .GroupBy(a => a.BaseQuestion!.QuestionType.ToString())
            .ToDictionary(
                g => g.Key,
                g => Math.Round((decimal)g.Average(a => a.Score!.Value), 2));

        var emailResult = await _openAIService.GenerateCongratulationEmail(
            professor.FullName ?? "Profesor",
            avgScore,
            sessions.Count,
            subjectNames,
            programName,
            categoryScores);

        if (emailResult.IsError)
            return BadRequest(new { error = emailResult.Errors.First().Description });

        return Ok(new
        {
            professorName = professor.FullName,
            email = professor.Email,
            averageScore = avgScore,
            totalEvaluations = sessions.Count,
            subjects = subjectNames,
            program = programName,
            categoryScores,
            htmlPreview = emailResult.Value
        });
    }
}

public record SendCongratulationsRequest(List<Guid> ProfessorIds);
