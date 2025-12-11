using Application.UseCase.Modules.Commands.ActivateCut;
using Application.UseCase.Modules.Commands.Create;
using Application.UseCase.Modules.Commands.Delete;
using Application.UseCase.Modules.Commands.Update;
using Application.UseCase.Modules.Queries.GetAll;
using Application.UseCase.Modules.Queries.GetById;
using Domain.Common.Querying;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ModulesController : BaseController
{
    private readonly IMediator _mediator;

    public ModulesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters pagination, [FromQuery] FilterParameters? filters)
    {
        var query = new GetAllModulesQuery(pagination, filters ?? new FilterParameters());
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetModuleByIdQuery(id);
        var result = await _mediator.Send(query);
        return result.Match<IActionResult>(
            module => Ok(module),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateModuleCommand command)
    {
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            id => CreatedAtAction(nameof(GetById), new { id = id }, command),
            errors => Problem(errors));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateModuleCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteModuleCommand(id);
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }

    /// <summary>
    /// Activa un corte para todas las materias del módulo y genera automáticamente
    /// los horarios y sesiones de evaluación para una jornada específica.
    /// </summary>
    /// <param name="moduleId">ID del módulo</param>
    /// <param name="request">Datos de activación incluyendo horarios para cada materia</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Información de los cortes activados y sesiones creadas</returns>
    /// <remarks>
    /// Este endpoint permite activar un corte completo (ej: Corte 1) para ambas materias
    /// de un módulo en una sola llamada, generando automáticamente:
    /// - Los cortes si no existen
    /// - Los horarios (ShiftSchedule) para cada materia
    /// - Las sesiones de evaluación (EvaluationSession) para todos los estudiantes inscritos
    /// 
    /// Ejemplo de uso:
    /// POST /api/Modules/{moduleId}/activate-cut
    /// {
    ///   "cutNumber": 1,
    ///   "shiftId": "guid-jornada",
    ///   "scheduledDate": "2024-12-15",
    ///   "schedules": [
    ///     { "subjectOrder": 1, "classStartTime": "08:00", "classEndTime": "10:00", "evaluationSendMinutesBefore": 10 },
    ///     { "subjectOrder": 2, "classStartTime": "10:15", "classEndTime": "12:15", "evaluationSendMinutesBefore": 10 }
    ///   ]
    /// }
    /// </remarks>
    [HttpPost("{moduleId:guid}/activate-cut")]
    public async Task<IActionResult> ActivateCut(
        Guid moduleId,
        [FromBody] ActivateModuleCutRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateModuleCutCommand(
            moduleId,
            request.CutNumber,
            request.ShiftId,
            request.ScheduledDate,
            request.Schedules);

        var result = await _mediator.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            response => Ok(response),
            errors => Problem(errors));
    }
}

/// <summary>
/// Request para activar un corte de módulo con generación automática de horarios.
/// </summary>
public record ActivateModuleCutRequest(
    /// <summary>
    /// Número de corte a activar (1, 2 o 3)
    /// </summary>
    int CutNumber,
    
    /// <summary>
    /// ID de la jornada (Diurno, Nocturno, etc.)
    /// </summary>
    Guid ShiftId,
    
    /// <summary>
    /// Fecha programada para las evaluaciones
    /// </summary>
    DateOnly ScheduledDate,
    
    /// <summary>
    /// Horarios para cada materia del módulo (debe incluir exactamente 2)
    /// </summary>
    List<SubjectScheduleDto> Schedules
);