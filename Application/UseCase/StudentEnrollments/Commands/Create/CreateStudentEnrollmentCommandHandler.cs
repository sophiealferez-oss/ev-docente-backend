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

namespace Application.UseCase.StudentEnrollments.Commands.Create;

public class CreateStudentEnrollmentCommandHandler : IRequestHandler<CreateStudentEnrollmentCommand, ErrorOr<Guid>>
{
    private readonly IStudentEnrollmentRepository _studentEnrollmentRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly ISubjectRepository _subjectRepository;
    private readonly IShiftScheduleRepository _shiftScheduleRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IProfessorSubjectRepository _professorSubjectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateStudentEnrollmentCommandHandler(
        IStudentEnrollmentRepository studentEnrollmentRepository,
        IStudentRepository studentRepository,
        ISubjectRepository subjectRepository,
        IShiftScheduleRepository shiftScheduleRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        IProfessorSubjectRepository professorSubjectRepository,
        IUnitOfWork unitOfWork)
    {
        _studentEnrollmentRepository = studentEnrollmentRepository;
        _studentRepository = studentRepository;
        _subjectRepository = subjectRepository;
        _shiftScheduleRepository = shiftScheduleRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _professorSubjectRepository = professorSubjectRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateStudentEnrollmentCommand request, CancellationToken cancellationToken)
    {
        // Check for duplicate enrollment
        var hasDuplicate = await _studentEnrollmentRepository.HasDuplicateEnrollment(
            new StudentId(request.StudentId),
            new ProgramId(request.ProgramId),
            new PeriodId(request.PeriodId),
            new ModuleId(request.ModuleId),
            request.SubjectId.HasValue ? new SubjectId(request.SubjectId.Value) : null,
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
            request.SubjectId.HasValue ? new SubjectId(request.SubjectId.Value) : null
        );

        _studentEnrollmentRepository.Add(studentEnrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Si el enrollment tiene una materia asignada, crear sesiones automáticamente para los horarios existentes
        if (studentEnrollment.SubjectId != null)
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
        // Obtener el estudiante para conocer su jornada
        var student = await _studentRepository.GetById(enrollment.StudentId);
        if (student == null)
        {
            return;
        }

        // Obtener la materia para conocer su orden
        var subject = await _subjectRepository.GetById(enrollment.SubjectId!);
        if (subject == null)
        {
            return;
        }

        // Buscar todos los horarios de la jornada del estudiante
        var allSchedules = await _shiftScheduleRepository.GetByShiftId(student.ShiftId);
        
        // Filtrar los horarios que correspondan a la materia del enrollment
        var relevantSchedules = allSchedules
            .Where(schedule => schedule.Cut.SubjectId == enrollment.SubjectId)
            .ToList();

        // Si NO hay horarios programados, no crear sesiones (se crearán cuando se programen los horarios)
        if (relevantSchedules.Count == 0)
        {
            return;
        }

        // Obtener el profesor asignado a la materia
        var professorSubject = await _professorSubjectRepository.GetActiveBySubjectId(
            enrollment.SubjectId!,
            cancellationToken);

        if (professorSubject == null)
        {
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
                professorSubject.SubjectId,
                professorSubject.ProfessorId);

            if (sessionResult.IsError)
            {
                continue; // Continuar con el siguiente horario si hay error
            }

            // Programar la sesión automáticamente porque ya existe un horario para este corte
            var session = sessionResult.Value;
            var newEvaluationWindow = schedule.CalculateEvaluationWindow();
            session.ScheduleEvaluation(newEvaluationWindow.StartUtc, newEvaluationWindow.EndUtc);
            _evaluationSessionRepository.Add(session);
        }
    }
}
