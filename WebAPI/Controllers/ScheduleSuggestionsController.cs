using Domain.Abstractions;
using Domain.Entities.Cuts;
using Domain.Entities.Shifts;
using Domain.Entities.EvaluationSessions;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScheduleSuggestionsController : BaseController
{
    private readonly IShiftRepository _shiftRepository;
    private readonly ICutRepository _cutRepository;
    private readonly IShiftScheduleRepository _shiftScheduleRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IModuleSubjectRepository _moduleSubjectRepository;
    private readonly IStudentEnrollmentRepository _studentEnrollmentRepository;
    private readonly IOpenAIService _openAIService;
    private readonly ILogger<ScheduleSuggestionsController> _logger;

    public ScheduleSuggestionsController(
        IShiftRepository shiftRepository,
        ICutRepository cutRepository,
        IShiftScheduleRepository shiftScheduleRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        IModuleSubjectRepository moduleSubjectRepository,
        IStudentEnrollmentRepository studentEnrollmentRepository,
        IOpenAIService openAIService,
        ILogger<ScheduleSuggestionsController> logger)
    {
        _shiftRepository = shiftRepository;
        _cutRepository = cutRepository;
        _shiftScheduleRepository = shiftScheduleRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _moduleSubjectRepository = moduleSubjectRepository;
        _studentEnrollmentRepository = studentEnrollmentRepository;
        _openAIService = openAIService;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene sugerencias de IA para fechas óptimas de evaluación por jornada y corte.
    /// </summary>
    [HttpPost("suggest")]
    public async Task<IActionResult> SuggestSchedule([FromBody] ScheduleSuggestionRequest request)
    {
        var shift = await _shiftRepository.GetById(new ShiftId(request.ShiftId));
        if (shift == null)
            return NotFound(new { error = "Jornada no encontrada" });

        var cut = await _cutRepository.GetById(new CutId(request.CutId));
        if (cut == null)
            return NotFound(new { error = "Corte no encontrado" });

        // Obtener materias del módulo-materia vinculadas al corte
        var moduleSubjects = await _moduleSubjectRepository.GetAll()
            .Where(ms => ms.Id == cut.ModuleSubjectId && !ms.IsDeleted)
            .Include(ms => ms.Subject)
            .Include(ms => ms.Module)
                .ThenInclude(m => m.Period)
                    .ThenInclude(p => p.Program)
            .ToListAsync();

        if (!moduleSubjects.Any())
            return BadRequest(new { error = "No hay materias vinculadas al corte" });

        var subjectNames = moduleSubjects
            .Where(ms => ms.Subject != null)
            .Select(ms => ms.Subject.Name!)
            .Distinct()
            .ToList();

        // Contar estudiantes matriculados
        var enrollmentCount = await _studentEnrollmentRepository.GetAll()
            .Where(e => moduleSubjects.Select(ms => ms.Id).Contains(e.ModuleSubjectId) && !e.IsDeleted)
            .CountAsync();

        // Obtener horarios existentes para esta jornada como patrones históricos
        var existingSchedules = await _shiftScheduleRepository.GetByShiftId(shift.Id);
        var historicalPatterns = existingSchedules
            .Where(s => !s.IsDeleted)
            .Select(s =>
            {
                var status = s.IsClosed ? "Cerrado" : "Abierto";
                return $"Fecha: {s.ScheduledDate:yyyy-MM-dd}, Orden: {s.SubjectOrder}, Hora: {s.ClassStartTime}-{s.ClassEndTime}, Estado: {status}";
            })
            .ToList();

        // Obtener estadísticas de sesiones de evaluación completadas
        var completedSessions = await _evaluationSessionRepository.GetAll()
            .Where(s => s.Status == EvaluationSessionStatus.Completed && s.ShiftId == shift.Id)
            .ToListAsync();

        if (completedSessions.Any())
        {
            var avgCompletionRate = completedSessions.Count;
            historicalPatterns.Add($"Total evaluaciones completadas en esta jornada: {avgCompletionRate}");
        }

        var cutInfo = $"Corte {cut.CutNumber}, Estado: {cut.Status}";
        if (cut.ActiveFrom.HasValue)
            cutInfo += $", Activo desde: {cut.ActiveFrom.Value:yyyy-MM-dd}";
        if (cut.ActiveUntil.HasValue)
            cutInfo += $", Hasta: {cut.ActiveUntil.Value:yyyy-MM-dd}";

        var result = await _openAIService.SuggestOptimalSchedule(
            shift.Name ?? "Sin nombre",
            cutInfo,
            enrollmentCount,
            subjectNames,
            historicalPatterns.Any() ? historicalPatterns : null);

        if (result.IsError)
            return BadRequest(new { error = result.Errors.First().Description });

        return Ok(new
        {
            shiftName = shift.Name,
            cutNumber = cut.CutNumber,
            cutStatus = cut.Status,
            totalStudents = enrollmentCount,
            subjects = subjectNames,
            existingSchedulesCount = existingSchedules.Count(s => !s.IsDeleted),
            aiSuggestion = result.Value
        });
    }

    /// <summary>
    /// Obtiene un resumen del estado actual de programación para una jornada.
    /// </summary>
    [HttpGet("status/{shiftId:guid}")]
    public async Task<IActionResult> GetScheduleStatus(Guid shiftId)
    {
        var shift = await _shiftRepository.GetById(new ShiftId(shiftId));
        if (shift == null)
            return NotFound(new { error = "Jornada no encontrada" });

        var schedules = await _shiftScheduleRepository.GetByShiftId(shift.Id);
        var activeSchedules = schedules.Where(s => !s.IsDeleted && !s.IsClosed).ToList();
        var closedSchedules = schedules.Where(s => !s.IsDeleted && s.IsClosed).ToList();

        var sessions = await _evaluationSessionRepository.GetAll()
            .Where(s => s.ShiftId == shift.Id)
            .ToListAsync();

        var scheduled = sessions.Count(s => s.Status == EvaluationSessionStatus.Scheduled);
        var inProgress = sessions.Count(s => s.Status == EvaluationSessionStatus.InProgress);
        var completed = sessions.Count(s => s.Status == EvaluationSessionStatus.Completed);
        var canceled = sessions.Count(s => s.Status == EvaluationSessionStatus.Canceled);

        return Ok(new
        {
            shiftName = shift.Name,
            schedules = new
            {
                active = activeSchedules.Count,
                closed = closedSchedules.Count,
                total = schedules.Count(s => !s.IsDeleted),
                details = activeSchedules.Select(s => new
                {
                    id = s.Id.Value,
                    scheduledDate = s.ScheduledDate.ToString("yyyy-MM-dd"),
                    subjectOrder = s.SubjectOrder,
                    classStartTime = s.ClassStartTime.ToString("HH:mm"),
                    classEndTime = s.ClassEndTime.ToString("HH:mm"),
                    evaluationMinutesBefore = s.EvaluationSendMinutesBefore
                })
            },
            evaluationSessions = new
            {
                scheduled,
                inProgress,
                completed,
                canceled,
                total = sessions.Count
            },
            completionRate = sessions.Count > 0
                ? Math.Round((decimal)completed / sessions.Count * 100, 1)
                : 0
        });
    }
}

public record ScheduleSuggestionRequest(Guid ShiftId, Guid CutId);
