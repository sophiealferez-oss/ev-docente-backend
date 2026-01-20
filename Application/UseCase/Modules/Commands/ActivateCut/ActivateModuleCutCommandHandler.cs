using Domain.Abstractions;
using Domain.Common.Time;
using Domain.DomainErrors;
using Domain.Entities.Cuts;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.ModuleSubjects;
using Domain.Entities.Modules;
using Domain.Entities.ShiftSchedules;
using Domain.Entities.Shifts;
using ErrorOr;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCase.Modules.Commands.ActivateCut;

/// <summary>
/// Handler para activar un corte de módulo completo (ambas materias) 
/// y crear automáticamente los horarios y sesiones de evaluación.
/// </summary>
public class ActivateModuleCutCommandHandler : IRequestHandler<ActivateModuleCutCommand, ErrorOr<ActivateModuleCutResponse>>
{
    private readonly IModuleRepository _moduleRepository;
    private readonly IModuleSubjectRepository _moduleSubjectRepository;
    private readonly ICutRepository _cutRepository;
    private readonly IShiftRepository _shiftRepository;
    private readonly IShiftScheduleRepository _shiftScheduleRepository;
    private readonly IStudentEnrollmentRepository _studentEnrollmentRepository;
    private readonly IProfessorSubjectRepository _professorSubjectRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ActivateModuleCutCommandHandler> _logger;

    public ActivateModuleCutCommandHandler(
        IModuleRepository moduleRepository,
        IModuleSubjectRepository moduleSubjectRepository,
        ICutRepository cutRepository,
        IShiftRepository shiftRepository,
        IShiftScheduleRepository shiftScheduleRepository,
        IStudentEnrollmentRepository studentEnrollmentRepository,
        IProfessorSubjectRepository professorSubjectRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        IUnitOfWork unitOfWork,
        ILogger<ActivateModuleCutCommandHandler> logger)
    {
        _moduleRepository = moduleRepository;
        _moduleSubjectRepository = moduleSubjectRepository;
        _cutRepository = cutRepository;
        _shiftRepository = shiftRepository;
        _shiftScheduleRepository = shiftScheduleRepository;
        _studentEnrollmentRepository = studentEnrollmentRepository;
        _professorSubjectRepository = professorSubjectRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ErrorOr<ActivateModuleCutResponse>> Handle(
        ActivateModuleCutCommand request, 
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Iniciando activación masiva de corte {CutNumber} para módulo {ModuleId}, jornada {ShiftId}",
            request.CutNumber, request.ModuleId, request.ShiftId);

        // 1. Validar que el módulo existe
        var module = await _moduleRepository.GetById(new ModuleId(request.ModuleId));
        if (module is null)
        {
            return Errors.Module.NotFound;
        }

        // 2. Validar que la jornada existe
        var shift = await _shiftRepository.GetById(new ShiftId(request.ShiftId));
        if (shift is null)
        {
            return Errors.Shift.NotFound;
        }

        // 3. Obtener todas las materias del módulo (siempre deben ser 2)
        var moduleSubjects = await _moduleSubjectRepository.GetByModuleIdAsync(
            new ModuleId(request.ModuleId), 
            cancellationToken);

        if (moduleSubjects.Count == 0)
        {
            return Error.NotFound(
                "Module.NoSubjects",
                $"El módulo {request.ModuleId} no tiene materias asignadas.");
        }

        if (moduleSubjects.Count != 2)
        {
            _logger.LogWarning(
                "El módulo {ModuleId} tiene {Count} materias en lugar de 2",
                request.ModuleId, moduleSubjects.Count);
        }

        // 4. Validar que hay un schedule para cada materia
        var schedulesByOrder = request.Schedules.ToDictionary(s => s.SubjectOrder);
        foreach (var ms in moduleSubjects)
        {
            if (!schedulesByOrder.ContainsKey(ms.SubjectNumber))
            {
                return Error.Validation(
                    "Schedule.MissingForSubject",
                    $"Falta el horario para la materia con SubjectOrder={ms.SubjectNumber} ({ms.Subject?.Name ?? "Sin nombre"})");
            }
        }

        // 5. Validar que los horarios no se solapan
        var sortedSchedules = request.Schedules.OrderBy(s => s.ClassStartTime).ToList();
        for (int i = 0; i < sortedSchedules.Count - 1; i++)
        {
            var current = sortedSchedules[i];
            var next = sortedSchedules[i + 1];
            
            if (current.ClassEndTime > next.ClassStartTime)
            {
                return Error.Validation(
                    "Schedule.Overlapping",
                    $"Los horarios se solapan: Materia {current.SubjectOrder} termina a las {current.ClassEndTime} " +
                    $"pero Materia {next.SubjectOrder} empieza a las {next.ClassStartTime}");
            }
        }

        // 6. Procesar cada materia del módulo
        var activatedCuts = new List<ActivatedCutInfo>();
        var createdSchedules = new List<CreatedScheduleInfo>();
        var totalSessionsCreated = 0;

        foreach (var moduleSubject in moduleSubjects)
        {
            var scheduleDto = schedulesByOrder[moduleSubject.SubjectNumber];
            
            var result = await ProcessModuleSubjectAsync(
                moduleSubject,
                request.CutNumber,
                shift,
                request.ScheduledDate,
                scheduleDto,
                cancellationToken);

            if (result.IsError)
            {
                return result.Errors;
            }

            var (cutInfo, scheduleInfo, sessionsCount) = result.Value;
            activatedCuts.Add(cutInfo);
            createdSchedules.Add(scheduleInfo);
            totalSessionsCreated += sessionsCount;
        }

        // 7. Guardar todo en una transacción
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Activación masiva completada: {CutsCount} cortes activados, {SchedulesCount} horarios creados, {SessionsCount} sesiones generadas",
            activatedCuts.Count, createdSchedules.Count, totalSessionsCreated);

        return new ActivateModuleCutResponse(
            request.ModuleId,
            request.CutNumber,
            request.ShiftId,
            request.ScheduledDate,
            activatedCuts,
            createdSchedules,
            totalSessionsCreated);
    }

    private async Task<ErrorOr<(ActivatedCutInfo CutInfo, CreatedScheduleInfo ScheduleInfo, int SessionsCount)>> ProcessModuleSubjectAsync(
        ModuleSubject moduleSubject,
        int cutNumber,
        Shift shift,
        DateOnly scheduledDate,
        SubjectScheduleDto scheduleDto,
        CancellationToken cancellationToken)
    {
        var subjectName = moduleSubject.Subject?.Name ?? $"Materia {moduleSubject.SubjectNumber}";
        
        _logger.LogDebug(
            "Procesando materia {SubjectName} (SubjectNumber={SubjectNumber})",
            subjectName, moduleSubject.SubjectNumber);

        // 1. Buscar o crear el corte
        var cutResult = await GetOrCreateCutAsync(moduleSubject, cutNumber, cancellationToken);
        if (cutResult.IsError)
        {
            return cutResult.Errors;
        }
        var cut = cutResult.Value;

        // 2. Activar el corte si está pendiente
        if (cut.Status == CutStatuses.Pending)
        {
            var activateResult = cut.Activate();
            if (activateResult.IsError)
            {
                return activateResult.Errors;
            }
            _cutRepository.Update(cut);
        }
        else if (cut.Status == CutStatuses.Active)
        {
            _logger.LogInformation(
                "El corte {CutId} para materia {SubjectName} ya estaba activo",
                cut.Id.Value, subjectName);
        }

        // 3. Convertir horarios a UTC
        var classStartUtc = BogotaTimeZoneHelper.ConvertLocalToUtc(scheduleDto.ClassStartTime);
        var classEndUtc = BogotaTimeZoneHelper.ConvertLocalToUtc(scheduleDto.ClassEndTime);

        if (classStartUtc >= classEndUtc)
        {
            return Error.Validation(
                "Schedule.InvalidTimeRange",
                $"La hora de inicio debe ser anterior a la hora de fin para la materia {subjectName}");
        }

        // 4. Verificar si ya existe un horario para este corte y jornada
        var existingSchedule = await _shiftScheduleRepository.GetByShiftIdAndSubjectOrder(
            shift.Id,
            moduleSubject.SubjectNumber,
            scheduledDate);

        ShiftSchedule shiftSchedule;
        if (existingSchedule != null && !existingSchedule.IsDeleted)
        {
            // Actualizar el horario existente
            existingSchedule.Update(
                scheduledDate,
                moduleSubject.SubjectNumber,
                classStartUtc,
                classEndUtc,
                scheduleDto.EvaluationSendMinutesBefore,
                cut.Id);
            shiftSchedule = existingSchedule;
            
            _logger.LogInformation(
                "Horario existente actualizado para materia {SubjectName}",
                subjectName);
        }
        else
        {
            // Crear nuevo horario
            shiftSchedule = new ShiftSchedule(
                new ShiftScheduleId(Guid.NewGuid()),
                shift.Id,
                cut.Id,
                moduleSubject.SubjectNumber,
                scheduledDate,
                classStartUtc,
                classEndUtc,
                scheduleDto.EvaluationSendMinutesBefore);
            
            _shiftScheduleRepository.Add(shiftSchedule);
            
            _logger.LogInformation(
                "Nuevo horario creado para materia {SubjectName}: {StartTime} - {EndTime}",
                subjectName, scheduleDto.ClassStartTime, scheduleDto.ClassEndTime);
        }

        // 5. Generar sesiones de evaluación
        var sessionsResult = await BuildEvaluationSessionsAsync(
            shiftSchedule,
            cut,
            moduleSubject,
            cancellationToken);

        if (sessionsResult.IsError)
        {
            return sessionsResult.Errors;
        }

        var sessionsCreated = sessionsResult.Value;

        return (
            new ActivatedCutInfo(
                cut.Id.Value,
                moduleSubject.Id.Value,
                moduleSubject.SubjectNumber,
                subjectName),
            new CreatedScheduleInfo(
                shiftSchedule.Id.Value,
                moduleSubject.SubjectNumber,
                scheduleDto.ClassStartTime,
                scheduleDto.ClassEndTime,
                sessionsCreated),
            sessionsCreated
        );
    }

    private async Task<ErrorOr<Cut>> GetOrCreateCutAsync(
        ModuleSubject moduleSubject,
        int cutNumber,
        CancellationToken cancellationToken)
    {
        // Buscar corte existente
        var existingCut = await _cutRepository.GetByModuleSubjectIdAndNumberAsync(
            moduleSubject.Id,
            cutNumber);

        if (existingCut is not null)
        {
            if (existingCut.Status == CutStatuses.Closed)
            {
                return Error.Validation(
                    "Cut.AlreadyClosed",
                    $"El corte {cutNumber} de la materia {moduleSubject.Subject?.Name ?? "desconocida"} ya fue cerrado y no puede reactivarse.");
            }
            return existingCut;
        }

        // Crear nuevo corte
        var cutResult = Cut.Create(
            new CutId(Guid.NewGuid()),
            moduleSubject.Id,
            cutNumber);

        if (cutResult.IsError)
        {
            return cutResult.Errors;
        }

        var newCut = cutResult.Value;
        _cutRepository.Add(newCut);

        _logger.LogInformation(
            "Nuevo corte {CutNumber} creado para materia {SubjectName}",
            cutNumber, moduleSubject.Subject?.Name ?? "desconocida");

        return newCut;
    }

    private async Task<ErrorOr<int>> BuildEvaluationSessionsAsync(
        ShiftSchedule shiftSchedule,
        Cut cut,
        ModuleSubject moduleSubject,
        CancellationToken cancellationToken)
    {
        // Obtener estudiantes inscritos en esta materia y jornada
        var enrollments = await _studentEnrollmentRepository.GetActiveBySubjectAndShift(
            moduleSubject.Id,
            shiftSchedule.ShiftId,
            cancellationToken);

        if (enrollments.Count == 0)
        {
            _logger.LogWarning(
                "No hay estudiantes inscritos en la materia {SubjectName} para la jornada {ShiftId}",
                moduleSubject.Subject?.Name ?? "desconocida", shiftSchedule.ShiftId.Value);
            return 0;
        }

        // Obtener profesor asignado
        var professorSubject = await _professorSubjectRepository.GetActiveByModuleSubjectId(
            moduleSubject.Id,
            cancellationToken);

        if (professorSubject is null)
        {
            return Error.NotFound(
                "ProfessorSubject.NotFound",
                $"No hay profesor asignado para la materia {moduleSubject.Subject?.Name ?? "desconocida"}");
        }

        // Calcular ventana de evaluación
        var evaluationWindow = shiftSchedule.CalculateEvaluationWindow();
        var sessionsCreated = 0;

        foreach (var enrollment in enrollments)
        {
            // Verificar si ya existe sesión para este estudiante y corte
            var existingSession = await _evaluationSessionRepository.GetByStudentEnrollmentAndCut(
                enrollment.Id,
                cut.Id,
                cancellationToken);

            if (existingSession is not null)
            {
                // Actualizar horario de sesión existente
                existingSession.ScheduleEvaluation(evaluationWindow.StartUtc, evaluationWindow.EndUtc);
                continue;
            }

            // Crear nueva sesión
            var sessionResult = EvaluationSession.Create(
                new EvaluationSessionId(Guid.NewGuid()),
                enrollment.Id,
                professorSubject.Id,
                cut.Id,
                enrollment.StudentId,
                enrollment.ProgramId,
                enrollment.PeriodId,
                enrollment.ModuleId,
                professorSubject.ModuleSubjectId,
                professorSubject.ProfessorId,
                enrollment.StudentShift.ShiftId);

            if (sessionResult.IsError)
            {
                _logger.LogWarning(
                    "Error creando sesión para estudiante {StudentId}: {Errors}",
                    enrollment.StudentId.Value, string.Join(", ", sessionResult.Errors));
                continue;
            }

            var session = sessionResult.Value;
            session.ScheduleEvaluation(evaluationWindow.StartUtc, evaluationWindow.EndUtc);
            
            _evaluationSessionRepository.Add(session);
            sessionsCreated++;
        }

        _logger.LogInformation(
            "Generadas {Count} sesiones de evaluación para materia {SubjectName}",
            sessionsCreated, moduleSubject.Subject?.Name ?? "desconocida");

        return sessionsCreated;
    }
}
