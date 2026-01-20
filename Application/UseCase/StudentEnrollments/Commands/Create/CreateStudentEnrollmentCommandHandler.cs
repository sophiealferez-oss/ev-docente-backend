using Domain.Abstractions;
using Domain.Entities.Programs;
using Domain.Entities.Modules;
using Domain.Entities.Periods;
using Domain.Entities.StudentEnrollments;
using Domain.Entities.Students;
using Domain.Entities.Subjects;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.ShiftSchedules;
using Domain.Entities.Cuts;
using Domain.Entities.ProfessorSubjects;
using Domain.Common.Time;
using Domain.DomainErrors;
using ErrorOr;
using Domain.Entities.ModuleSubjects;
using Domain.Entities.Shifts;
using Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace Application.UseCase.StudentEnrollments.Commands.Create;

public class CreateStudentEnrollmentCommandHandler : IRequestHandler<CreateStudentEnrollmentCommand, ErrorOr<Guid>>
{
    private readonly IStudentEnrollmentRepository _studentEnrollmentRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IStudentShiftRepository _studentShiftRepository;
    private readonly IShiftScheduleRepository _shiftScheduleRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IProfessorSubjectRepository _professorSubjectRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateStudentEnrollmentCommandHandler> _logger;

    public CreateStudentEnrollmentCommandHandler(
        IStudentEnrollmentRepository studentEnrollmentRepository,
        IStudentRepository studentRepository,
        IStudentShiftRepository studentShiftRepository,
        ISubjectRepository subjectRepository,
        IShiftScheduleRepository shiftScheduleRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        IProfessorSubjectRepository professorSubjectRepository,
        IUnitOfWork unitOfWork,
        ILogger<CreateStudentEnrollmentCommandHandler> logger)
    {
        _studentEnrollmentRepository = studentEnrollmentRepository;
        _studentRepository = studentRepository;
        _studentShiftRepository = studentShiftRepository;
        _shiftScheduleRepository = shiftScheduleRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _professorSubjectRepository = professorSubjectRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateStudentEnrollmentCommand request, CancellationToken cancellationToken)
    {
        // Check for duplicate enrollment
        var hasDuplicate = await _studentEnrollmentRepository.HasDuplicateEnrollment(
            new StudentId(request.StudentId),
            new ProgramId(request.ProgramId),
            new PeriodId(request.PeriodId),
            new ModuleId(request.ModuleId),
            request.ModuleSubjectId.HasValue ? new ModuleSubjectId(request.ModuleSubjectId.Value) : null,
            cancellationToken);

        if (hasDuplicate)
        {
            return Errors.StudentEnrollment.DuplicateEnrollment;
        }

        var studentEnrollment = new StudentEnrollment(
            new StudentEnrollmentId(Guid.NewGuid()),
            new StudentId(request.StudentId),
            new ProgramId(request.ProgramId),
            new PeriodId(request.PeriodId),
            new ModuleId(request.ModuleId),
            new StudentShiftId(request.StudentShiftId),
            request.ModuleSubjectId.HasValue ? new ModuleSubjectId(request.ModuleSubjectId.Value) : null
        );

        _studentEnrollmentRepository.Add(studentEnrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Si el enrollment tiene una materia asignada, crear sesiones automáticamente para los horarios existentes
        if (studentEnrollment.ModuleSubjectId != null)
        {
            await CreateSessionsForExistingSchedules(studentEnrollment, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return studentEnrollment.Id.Value;
    }

    private async Task CreateSessionsForExistingSchedules(
        StudentEnrollment enrollment,
        CancellationToken cancellationToken)
    {
        // Obtener el ModuleSubject para conocer su orden
        var moduleSubject = await _professorSubjectRepository.GetActiveByModuleSubjectId(enrollment.ModuleSubjectId!);
        if (moduleSubject == null)
        {
            _logger.LogWarning(
                "No se pudo crear sesiones para enrollment {EnrollmentId}: ModuleSubject {ModuleSubjectId} no tiene profesor activo asignado",
                enrollment.Id.Value, enrollment.ModuleSubjectId!.Value);
            return;
        }

        // Recuperar el StudentShift para obtener el ShiftId
        var studentShift = await _studentShiftRepository.GetByIdAsync(enrollment.StudentShiftId, cancellationToken);

        if (studentShift == null)
        {
            _logger.LogWarning(
                "No se encontró StudentShift con ID {StudentShiftId} para el enrollment {EnrollmentId}",
                enrollment.StudentShiftId.Value, enrollment.Id.Value);
            return;
        }

        // Buscar todos los horarios de la jornada del enrollment
        var allSchedules = await _shiftScheduleRepository.GetByShiftId(studentShift.ShiftId);

        // Filtrar los horarios que correspondan a la materia del enrollment
        var relevantSchedules = allSchedules
            .Where(schedule => schedule.Cut.ModuleSubjectId == enrollment.ModuleSubjectId)
            .ToList();

        // Si NO hay horarios programados, no crear sesiones (se crearán cuando se programen los horarios)
        if (relevantSchedules.Count == 0)
        {
            return;
        }

        // Obtener el profesor asignado a la materia
        var professorSubject = await _professorSubjectRepository.GetActiveByModuleSubjectId(
            enrollment.ModuleSubjectId!,
            cancellationToken);

        if (professorSubject == null)
        {
            _logger.LogWarning(
                "No se pudo crear sesiones para enrollment {EnrollmentId}: No hay profesor activo para ModuleSubject {ModuleSubjectId}",
                enrollment.Id.Value, enrollment.ModuleSubjectId!.Value);
            return;
        }

        // Crear sesiones para cada horario encontrado
        foreach (var schedule in relevantSchedules)
        {
            // Verificar si ya existe una sesión para este enrollment y corte
            var existingSession = await _evaluationSessionRepository.GetByStudentEnrollmentAndCut(
                enrollment.Id,
                schedule.CutId,
                cancellationToken);

            if (existingSession != null)
            {
                // Si la sesión ya existe pero no está programada, programarla con el horario existente
                // (Esto solo sucede si ya existe un horario programado para este corte)
                if (existingSession.ScheduledDateTime == null)
                {
                    var existingEvaluationWindow = schedule.CalculateEvaluationWindow();
                    existingSession.ScheduleEvaluation(existingEvaluationWindow.StartUtc, existingEvaluationWindow.EndUtc);
                }
                continue;
            }

            // Crear nueva sesión SOLO porque ya existe un horario programado para este corte
            var sessionResult = EvaluationSession.Create(
                new EvaluationSessionId(Guid.NewGuid()),
                enrollment.Id,
                professorSubject.Id,
                schedule.CutId,
                enrollment.StudentId,
                enrollment.ProgramId,
                enrollment.PeriodId,
                enrollment.ModuleId,
                professorSubject.ModuleSubjectId,
                professorSubject.ProfessorId,
                studentShift.ShiftId);

            if (sessionResult.IsError)
            {
                _logger.LogWarning(
                    "Error creando sesión de evaluación para enrollment {EnrollmentId}, Cut {CutId}: {Errors}",
                    enrollment.Id.Value, schedule.CutId.Value,
                    string.Join(", ", sessionResult.Errors.Select(e => e.Description)));
                continue;
            }

            // Programar la sesión automáticamente porque ya existe un horario programado para este corte
            var session = sessionResult.Value;
            var newEvaluationWindow = schedule.CalculateEvaluationWindow();
            session.ScheduleEvaluation(newEvaluationWindow.StartUtc, newEvaluationWindow.EndUtc);
            _evaluationSessionRepository.Add(session);
        }
    }
}