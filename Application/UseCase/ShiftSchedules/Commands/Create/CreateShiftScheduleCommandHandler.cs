using Domain.Abstractions;
using Domain.Common.Time;
using Domain.DomainErrors;
using Domain.Entities.Cuts;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.ShiftSchedules;
using Domain.Entities.Shifts;
using Domain.Entities.StudentEnrollments;
using ErrorOr;
using MediatR;

namespace Application.UseCase.ShiftSchedules.Commands.Create;

public class CreateShiftScheduleCommandHandler : IRequestHandler<CreateShiftScheduleCommand, ErrorOr<Guid>>
{
    private readonly IShiftScheduleRepository _shiftScheduleRepository;
    private readonly IShiftRepository _shiftRepository;
    private readonly ICutRepository _cutRepository;
    private readonly IStudentEnrollmentRepository _studentEnrollmentRepository;
    private readonly IProfessorSubjectRepository _professorSubjectRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateShiftScheduleCommandHandler(
        IShiftScheduleRepository shiftScheduleRepository,
        IShiftRepository shiftRepository,
        ICutRepository cutRepository,
        IStudentEnrollmentRepository studentEnrollmentRepository,
        IProfessorSubjectRepository professorSubjectRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        IUnitOfWork unitOfWork)
    {
        _shiftScheduleRepository = shiftScheduleRepository;
        _shiftRepository = shiftRepository;
        _cutRepository = cutRepository;
        _studentEnrollmentRepository = studentEnrollmentRepository;
        _professorSubjectRepository = professorSubjectRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateShiftScheduleCommand request, CancellationToken cancellationToken)
    {
        var shift = await _shiftRepository.GetById(new ShiftId(request.ShiftId));
        if (shift == null)
        {
            return Errors.Shift.NotFound;
        }

        // Obtener el corte vigente o el especificado manualmente
        Cut? cut = null;
        if (request.CutId.HasValue)
        {
            cut = await _cutRepository.GetById(new CutId(request.CutId.Value));
        }
        else
        {
            cut = await _cutRepository.GetActiveCutAsync(cancellationToken);
        }

        if (cut is null)
        {
            return Errors.Cut.NotFound;
        }

        // if (!cut.IsActive)
        // {
        //     return Errors.Cut.NotActive;
        // }

        // Validar que el tiempo de inicio sea anterior al tiempo de fin
        var classStartUtc = BogotaTimeZoneHelper.ConvertLocalToUtc(request.ClassStartTime);
        var classEndUtc = BogotaTimeZoneHelper.ConvertLocalToUtc(request.ClassEndTime);

        if (classStartUtc >= classEndUtc)
        {
            return Errors.ShiftSchedule.InvalidTimeRange;
        }

        // Verificar si ya existe un horario para este orden de materia en este turno
        var existingSchedule = await _shiftScheduleRepository.GetByShiftIdAndSubjectOrder(
            new ShiftId(request.ShiftId),
            request.SubjectOrder,
            request.ScheduledDate);

        if (existingSchedule != null && !existingSchedule.IsDeleted)
        {
            return Errors.ShiftSchedule.AlreadyExists;
        }

        // Verificar si existe un horario idéntico (mismo tiempo) en diferente orden
        var duplicateTimeSchedule = await _shiftScheduleRepository.GetDuplicateTimeSchedule(
            new ShiftId(request.ShiftId),
            request.ScheduledDate,
            classStartUtc,
            classEndUtc);

        if (duplicateTimeSchedule != null)
        {
            return Errors.ShiftSchedule.DuplicateTimeSchedule;
        }

        // Verificar si hay horarios que se solapan
        var overlappingSchedules = await _shiftScheduleRepository.GetOverlappingSchedules(
            new ShiftId(request.ShiftId),
            request.ScheduledDate,
            classStartUtc,
            classEndUtc);

        if (overlappingSchedules.Any())
        {
            return Errors.ShiftSchedule.OverlappingSchedule;
        }

        var shiftSchedule = new ShiftSchedule(
            new ShiftScheduleId(Guid.NewGuid()),
            new ShiftId(request.ShiftId),
            cut.Id,
            request.SubjectOrder,
            request.ScheduledDate,
            classStartUtc,
            classEndUtc,
            request.EvaluationSendMinutesBefore);

        var sessionsResult = await BuildEvaluationSessionsForSchedule(
            shiftSchedule,
            cut,
            cancellationToken);

        if (sessionsResult.IsError)
        {
            return sessionsResult.Errors;
        }

        var newSessions = sessionsResult.Value;

        _shiftScheduleRepository.Add(shiftSchedule);
        foreach (var session in newSessions)
        {
            _evaluationSessionRepository.Add(session);
        }
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var createdUtc = DateTime.SpecifyKind(shiftSchedule.CreatedAt, DateTimeKind.Utc);
        Console.WriteLine($"Horario creado para la hora {createdUtc:HH:mm} del día {createdUtc:dd} del mes {createdUtc:MM} del año {createdUtc:yyyy}");

        return shiftSchedule.Id.Value;
    }

    private async Task<ErrorOr<List<EvaluationSession>>> BuildEvaluationSessionsForSchedule(
        ShiftSchedule shiftSchedule,
        Cut cut,
        CancellationToken cancellationToken)
    {
        var enrollments = await _studentEnrollmentRepository.GetActiveBySubjectAndShift(
            cut.SubjectId,
            shiftSchedule.ShiftId,
            cancellationToken);

        if (enrollments.Count == 0)
        {
            // Aún así, buscar sesiones sin programar del mismo corte que puedan pertenecer a esta jornada
            await ProgramUnscheduleSessionsForCut(shiftSchedule, cut, null, cancellationToken);
            return new List<EvaluationSession>();
        }

        var professorSubject = await _professorSubjectRepository.GetActiveBySubjectId(
            cut.SubjectId,
            cancellationToken);

        if (professorSubject is null)
        {
            return Errors.ProfessorSubject.NotFound;
        }

        var evaluationWindow = shiftSchedule.CalculateEvaluationWindow();
        var newSessions = new List<EvaluationSession>();
        var enrollmentIds = enrollments.Select(e => e.Id).ToHashSet();

        foreach (var enrollment in enrollments)
        {
            var existingSession = await _evaluationSessionRepository.GetByStudentEnrollmentAndCut(
                enrollment.Id,
                cut.Id,
                cancellationToken);

            if (existingSession is not null)
            {
                // Si la sesión existe pero no está programada, programarla
                if (existingSession.ScheduledDateTime == null)
                {
                    existingSession.ScheduleEvaluation(evaluationWindow.StartUtc, evaluationWindow.EndUtc);
                }
                else
                {
                    // Si ya está programada, actualizar con el nuevo horario
                    existingSession.ScheduleEvaluation(evaluationWindow.StartUtc, evaluationWindow.EndUtc);
                }
                continue;
            }

            var sessionResult = EvaluationSession.Create(
                new EvaluationSessionId(Guid.NewGuid()),
                enrollment.Id,
                professorSubject.Id,
                cut.Id,
                enrollment.StudentId,
                enrollment.ProgramId,
                enrollment.PeriodId,
                enrollment.ModuleId,
                professorSubject.SubjectId,
                professorSubject.ProfessorId);

            if (sessionResult.IsError)
            {
                return sessionResult.Errors;
            }

            var session = sessionResult.Value;
            session.ScheduleEvaluation(evaluationWindow.StartUtc, evaluationWindow.EndUtc);
            newSessions.Add(session);
        }

        // Buscar y programar sesiones sin programar del mismo corte que pertenezcan a estudiantes de esta jornada
        await ProgramUnscheduleSessionsForCut(shiftSchedule, cut, enrollmentIds, cancellationToken);

        return newSessions;
    }

    private async Task ProgramUnscheduleSessionsForCut(
        ShiftSchedule shiftSchedule,
        Cut cut,
        HashSet<StudentEnrollmentId>? enrollmentIds = null,
        CancellationToken cancellationToken = default)
    {
        // Buscar todas las sesiones del corte (ya incluyen StudentEnrollment.Student)
        var allSessions = await _evaluationSessionRepository.GetByCutId(cut.Id, cancellationToken);
        
        var evaluationWindow = shiftSchedule.CalculateEvaluationWindow();

        foreach (var session in allSessions)
        {
            // Si la sesión ya está programada, saltarla
            if (session.ScheduledDateTime != null)
            {
                continue;
            }

            // Si se proporcionaron enrollmentIds, verificar que la sesión pertenezca a uno de ellos
            if (enrollmentIds != null && !enrollmentIds.Contains(session.StudentEnrollmentId))
            {
                continue;
            }

            // Verificar que el estudiante pertenezca a la jornada del horario
            if (session.StudentEnrollment?.Student?.ShiftId != shiftSchedule.ShiftId)
            {
                continue;
            }

            // Programar la sesión
            session.ScheduleEvaluation(evaluationWindow.StartUtc, evaluationWindow.EndUtc);
        }

        // Las sesiones se actualizarán automáticamente al guardar cambios
    }
}

