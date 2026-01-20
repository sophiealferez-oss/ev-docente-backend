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
using Domain.Entities.ModuleSubjects;

namespace Application.UseCase.EvaluationSessions.Commands.Create;

public class CreateEvaluationSessionCommandHandler : IRequestHandler<CreateEvaluationSessionCommand, ErrorOr<Guid>>
{
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IStudentEnrollmentRepository _studentEnrollmentRepository;
    private readonly IProfessorSubjectRepository _professorSubjectRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly ICutRepository _cutRepository;
    private readonly ISubjectRepository _subjectRepository; // Potentially remove or refactor this later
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
        var studentEnrollment = await _studentEnrollmentRepository.GetById(
            new StudentEnrollmentId(request.StudentEnrollmentId));
        
        if (studentEnrollment == null || studentEnrollment.IsDeleted)
        {
            return Errors.EvaluationSession.StudentEnrollmentNotFound;
        }

        var professorSubject = await _professorSubjectRepository.GetById(
            new ProfessorSubjectId(request.ProfessorSubjectId));
        
        if (professorSubject == null || professorSubject.IsDeleted)
        {
            return Errors.EvaluationSession.ProfessorSubjectNotFound;
        }

        // Validar que la asignatura del profesor coincide con la asignatura de la inscripción del estudiante
        if (studentEnrollment.ModuleSubjectId == null || 
            studentEnrollment.ModuleSubjectId != professorSubject.ModuleSubjectId)
        {
            return Errors.EvaluationSession.SubjectMismatch;
        }

        var cut = await _cutRepository.GetById(new CutId(request.CutId));
        if (cut == null || cut.IsDeleted)
        {
            return Errors.Cut.NotFound;
        }

        // Validar que el corte pertenece a la misma asignatura
        if (cut.ModuleSubjectId != professorSubject.ModuleSubjectId)
        {
            return Errors.EvaluationSession.SubjectMismatch;
        }

        var existingSession = await _evaluationSessionRepository.GetByStudentEnrollmentAndCut(
            studentEnrollment.Id,
            cut.Id,
            cancellationToken);

        if (existingSession != null)
        {
            var existingStudent = await _studentRepository.GetById(studentEnrollment.StudentId);
            if (existingStudent != null)
            {
                // Access subject number via ModuleSubject and Subject navigation properties
                // Assuming professorSubject is loaded with ModuleSubject (and its Subject)
                // If not, we might need to load it explicitly or adjust repository fetches.
                if (professorSubject.ModuleSubject?.Subject != null)
                {
                    // Usar el ShiftId del StudentEnrollment en lugar del estudiante directamente
                    var shiftSchedule = await _shiftScheduleRepository.GetByShiftIdAndSubjectOrderAndCutId(
                        studentEnrollment.StudentShift.ShiftId,
                        professorSubject.ModuleSubject.SubjectNumber, // Use new path
                        cut.Id);

                    if (shiftSchedule != null)
                    {
                        var evaluationWindow = shiftSchedule.CalculateEvaluationWindow();
                        existingSession.ScheduleEvaluation(evaluationWindow.StartUtc, evaluationWindow.EndUtc);
                        await _unitOfWork.SaveChangesAsync(cancellationToken);
                    }
                }
            }
            return existingSession.Id.Value;
        }

        var evaluationSessionResult = EvaluationSession.Create(
            new EvaluationSessionId(Guid.NewGuid()),
            studentEnrollment.Id,
            professorSubject.Id,
            cut.Id,
            studentEnrollment.StudentId,
            studentEnrollment.ProgramId,
            studentEnrollment.PeriodId,
            studentEnrollment.ModuleId,
            professorSubject.ModuleSubjectId, // Changed to ModuleSubjectId
            professorSubject.ProfessorId,
            studentEnrollment.StudentShift.ShiftId
        );

        if (evaluationSessionResult.IsError)
        {
            return evaluationSessionResult.Errors;
        }

        var evaluationSession = evaluationSessionResult.Value;

        var student = await _studentRepository.GetById(studentEnrollment.StudentId);
        if (student != null)
        {
            // Access subject number via ModuleSubject and Subject navigation properties
            // Assuming professorSubject is loaded with ModuleSubject (and its Subject)
            // If not, we might need to load it explicitly or adjust repository fetches.
            if (professorSubject.ModuleSubject?.Subject != null)
            {
                // Acceder al StudentEnrollment para obtener el ShiftId
                var enrollment = await _studentEnrollmentRepository.GetById(evaluationSession.StudentEnrollmentId);
                if (enrollment != null)
                {
                    var shiftSchedule = await _shiftScheduleRepository.GetByShiftIdAndSubjectOrderAndCutId(
                        enrollment.StudentShift.ShiftId,
                        professorSubject.ModuleSubject.SubjectNumber, // Use new path
                        cut.Id);

                    if (shiftSchedule != null)
                    {
                        var evaluationWindow = shiftSchedule.CalculateEvaluationWindow();
                        evaluationSession.ScheduleEvaluation(evaluationWindow.StartUtc, evaluationWindow.EndUtc);
                    }
                }
            }
        }

        _evaluationSessionRepository.Add(evaluationSession);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return evaluationSession.Id.Value;
    }
}
