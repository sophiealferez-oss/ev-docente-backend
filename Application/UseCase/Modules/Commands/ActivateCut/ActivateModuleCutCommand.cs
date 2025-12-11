using Application.Abstractions.Messaging;

namespace Application.UseCase.Modules.Commands.ActivateCut;

/// <summary>
/// Comando para activar un corte de un módulo completo (ambas materias) 
/// y generar automáticamente los horarios y sesiones de evaluación.
/// </summary>
public record ActivateModuleCutCommand(
    Guid ModuleId,
    int CutNumber,
    Guid ShiftId,
    DateOnly ScheduledDate,
    List<SubjectScheduleDto> Schedules
) : ICommand<ActivateModuleCutResponse>;

/// <summary>
/// DTO para especificar el horario de cada materia del módulo.
/// </summary>
public record SubjectScheduleDto(
    int SubjectOrder,
    TimeOnly ClassStartTime,
    TimeOnly ClassEndTime,
    int EvaluationSendMinutesBefore = 10
);

/// <summary>
/// Respuesta del comando con información de los cortes activados y sesiones creadas.
/// </summary>
public record ActivateModuleCutResponse(
    Guid ModuleId,
    int CutNumber,
    Guid ShiftId,
    DateOnly ScheduledDate,
    List<ActivatedCutInfo> ActivatedCuts,
    List<CreatedScheduleInfo> CreatedSchedules,
    int TotalSessionsCreated
);

/// <summary>
/// Información de un corte activado.
/// </summary>
public record ActivatedCutInfo(
    Guid CutId, 
    Guid ModuleSubjectId, 
    int SubjectOrder,
    string SubjectName
);

/// <summary>
/// Información de un horario creado.
/// </summary>
public record CreatedScheduleInfo(
    Guid ScheduleId, 
    int SubjectOrder,
    TimeOnly ClassStartTime,
    TimeOnly ClassEndTime,
    int SessionsCreated
);
