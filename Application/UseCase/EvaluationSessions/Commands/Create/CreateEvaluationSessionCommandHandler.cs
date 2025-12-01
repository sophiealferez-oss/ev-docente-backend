using Domain.Entities.Programs;
using Domain.Entities.Cuts;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.Modules;
using Domain.Entities.Periods;
using Domain.Entities.Professors;
using Domain.Entities.Students;
using Domain.Entities.Subjects;
using Domain.Entities.StudentEnrollments;
using Domain.Entities.ProfessorSubjects;
using Domain.Entities.ShiftSchedules;
using Domain.DomainErrors;
using Domain.Abstractions;
using ErrorOr;

namespace Application.UseCase.EvaluationSessions.Commands.Create;

public class CreateEvaluationSessionCommandHandler : IRequestHandler<CreateEvaluationSessionCommand, ErrorOr<Guid>>
{
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IStudentEnrollmentRepository _studentEnrollmentRepository;
    private readonly IProfessorSubjectRepository _professorSubjectRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly ICutRepository _cutRepository;
    private readonly ISubjectRepository _subjectRepository;
    private readonly IPeriodRepository _periodRepository;
    private readonly IShiftScheduleRepository _shiftScheduleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateEvaluationSessionCommandHandler(
        IEvaluationSessionRepository evaluationSessionRepository,
        IStudentEnrollmentRepository studentEnrollmentRepository,
        IProfessorSubjectRepository professorSubjectRepository,
        IStudentRepository studentRepository,
        ICutRepository cutRepository,
        ISubjectRepository subjectRepository,
        IPeriodRepository periodRepository,
        IShiftScheduleRepository shiftScheduleRepository,
        IUnitOfWork unitOfWork)
    {
        _evaluationSessionRepository = evaluationSessionRepository;
        _studentEnrollmentRepository = studentEnrollmentRepository;
        _professorSubjectRepository = professorSubjectRepository;
        _studentRepository = studentRepository;
        _cutRepository = cutRepository;
        _subjectRepository = subjectRepository;
        _periodRepository = periodRepository;
        _shiftScheduleRepository = shiftScheduleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateEvaluationSessionCommand request, CancellationToken cancellationToken)
    {
        // Validar que la inscripción del estudiante existe y es válida
        var studentEnrollment = await _studentEnrollmentRepository.GetById(
            new StudentEnrollmentId(request.StudentEnrollmentId));
        
        if (studentEnrollment == null || studentEnrollment.IsDeleted)
        {
            return Errors.EvaluationSession.StudentEnrollmentNotFound;
        }

        // Validar que la asignación del profesor existe y es válida
        var professorSubject = await _professorSubjectRepository.GetById(
            new ProfessorSubjectId(request.ProfessorSubjectId));
        
        if (professorSubject == null || professorSubject.IsDeleted)
        {
            return Errors.EvaluationSession.ProfessorSubjectNotFound;
        }

        // Validar que la asignatura del profesor coincide con la asignatura de la inscripción del estudiante
        if (studentEnrollment.SubjectId == null || 
            studentEnrollment.SubjectId != professorSubject.SubjectId)
        {
            return Errors.EvaluationSession.SubjectMismatch;
        }

        // Validar que el corte existe
        var cut = await _cutRepository.GetById(new CutId(request.CutId));
        if (cut == null || cut.IsDeleted)
        {
            return Errors.Cut.NotFound;
        }

        // if (!cut.IsActive)
        // {
        //     return Errors.Cut.NotActive;
        // }

        // Validar que el corte pertenece a la misma asignatura
        if (cut.SubjectId != professorSubject.SubjectId)
        {
            return Errors.EvaluationSession.SubjectMismatch;
        }

        // Verificar si ya existe una sesión para este enrollment y corte
        var existingSession = await _evaluationSessionRepository.GetByStudentEnrollmentAndCut(
            studentEnrollment.Id,
            cut.Id,
            cancellationToken);

        if (existingSession != null)
        {
            // Si la sesión ya existe, verificar si tiene horario programado y actualizarlo si es necesario
            var existingStudent = await _studentRepository.GetById(studentEnrollment.StudentId);
            if (existingStudent != null)
            {
                var existingSubject = await _subjectRepository.GetById(professorSubject.SubjectId);
                if (existingSubject != null)
                {
                    var shiftSchedule = await _shiftScheduleRepository.GetByShiftIdAndSubjectOrderAndCutId(
                        existingStudent.ShiftId,
                        existingSubject.SubjectNumber,
                        cut.Id);

                    if (shiftSchedule != null)
                    {
                        var evaluationWindow = shiftSchedule.CalculateEvaluationWindow();
                        existingSession.ScheduleEvaluation(evaluationWindow.StartUtc, evaluationWindow.EndUtc);
                        await _unitOfWork.SaveChangesAsync(cancellationToken);
                    }
                }
            }
            // Retornar el ID de la sesión existente en lugar de crear una duplicada
            return existingSession.Id.Value;
        }

        // Crear la sesión de evaluación usando las relaciones prevalidadas
        var evaluationSessionResult = EvaluationSession.Create(
            new EvaluationSessionId(Guid.NewGuid()),
            studentEnrollment.Id,
            professorSubject.Id,
            cut.Id,
            studentEnrollment.StudentId,
            studentEnrollment.ProgramId,
            studentEnrollment.PeriodId,
            studentEnrollment.ModuleId,
            professorSubject.SubjectId,
            professorSubject.ProfessorId
        );

        if (evaluationSessionResult.IsError)
        {
            return evaluationSessionResult.Errors;
        }

        var evaluationSession = evaluationSessionResult.Value;

        // Buscar horario programado para este corte
        // Si no existe, la sesión se crea sin programar y se programará cuando se cree el horario
        var student = await _studentRepository.GetById(studentEnrollment.StudentId);
        if (student != null)
        {
            var subject = await _subjectRepository.GetById(professorSubject.SubjectId);

            if (subject != null)
            {
                var shiftSchedule = await _shiftScheduleRepository.GetByShiftIdAndSubjectOrderAndCutId(
                    student.ShiftId,
                    subject.SubjectNumber,
                    cut.Id);

                if (shiftSchedule != null)
                {
                    var evaluationWindow = shiftSchedule.CalculateEvaluationWindow();
                    evaluationSession.ScheduleEvaluation(evaluationWindow.StartUtc, evaluationWindow.EndUtc);
                }
                // Si no existe horario, la sesión se crea sin programar (ScheduledDateTime = null)
                // Se programará automáticamente cuando se cree el horario para ese corte
            }
        }

        _evaluationSessionRepository.Add(evaluationSession);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return evaluationSession.Id.Value;
    }
}
