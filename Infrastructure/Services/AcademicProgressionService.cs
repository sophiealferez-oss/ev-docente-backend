using Domain.Abstractions;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.Students;
using Domain.Entities.Cuts;
using Domain.Entities.Subjects;
using Domain.Entities.Modules;
using Domain.Entities.Periods;
using Domain.Entities.Programs;
using Domain.Entities.Shifts;
using Domain.Entities.Professors;
using Domain.Entities.StudentEnrollments;
using Domain.Entities.ProfessorSubjects;
using Domain.Entities.ShiftSchedules;
using ErrorOr;
using static Domain.Entities.EvaluationSessions.EvaluationSessionStatus;

namespace Infrastructure.Services;

public class AcademicProgressionService : IAcademicProgressionService
{
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IStudentEnrollmentRepository _studentEnrollmentRepository;
    private readonly IProfessorSubjectRepository _professorSubjectRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly ICutRepository _cutRepository;
    private readonly ISubjectRepository _subjectRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly IPeriodRepository _periodRepository;
    private readonly IProgramRepository _programRepository;
    private readonly IShiftScheduleRepository _shiftScheduleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AcademicProgressionService(
        IEvaluationSessionRepository evaluationSessionRepository,
        IStudentEnrollmentRepository studentEnrollmentRepository,
        IProfessorSubjectRepository professorSubjectRepository,
        IStudentRepository studentRepository,
        ICutRepository cutRepository,
        ISubjectRepository subjectRepository,
        IModuleRepository moduleRepository,
        IPeriodRepository periodRepository,
        IProgramRepository programRepository,
        IShiftScheduleRepository shiftScheduleRepository,
        IUnitOfWork unitOfWork)
    {
        _evaluationSessionRepository = evaluationSessionRepository;
        _studentEnrollmentRepository = studentEnrollmentRepository;
        _professorSubjectRepository = professorSubjectRepository;
        _studentRepository = studentRepository;
        _cutRepository = cutRepository;
        _subjectRepository = subjectRepository;
        _moduleRepository = moduleRepository;
        _periodRepository = periodRepository;
        _programRepository = programRepository;
        _shiftScheduleRepository = shiftScheduleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<EvaluationSession>> GetOrCreateNextEvaluationSession(
        StudentId studentId,
        EvaluationSession completedSession)
    {
        // Obtener el estudiante para conocer su jornada
        var student = await _studentRepository.GetById(studentId);
        if (student == null)
        {
            return Domain.DomainErrors.Errors.Student.NotFound;
        }

        // Determinar el siguiente corte, materia o módulo
        var currentCut = await _cutRepository.GetById(completedSession.CutId);
        if (currentCut == null)
        {
            return Domain.DomainErrors.Errors.Cut.NotFound;
        }

        var currentSubject = await _subjectRepository.GetById(completedSession.SubjectId);
        if (currentSubject == null)
        {
            return Domain.DomainErrors.Errors.Subject.NotFound;
        }

        var currentModule = await _moduleRepository.GetById(completedSession.ModuleId);
        if (currentModule == null)
        {
            return Domain.DomainErrors.Errors.Module.NotFound;
        }

        var currentPeriod = await _periodRepository.GetById(completedSession.PeriodId);
        if (currentPeriod == null)
        {
            return Domain.DomainErrors.Errors.Period.NotFound;
        }

        // Lógica de progresión: Corte 1 -> Corte 2 -> Corte 3 -> Siguiente Materia -> Siguiente Módulo
        CutId? nextCutId = null;
        SubjectId? nextSubjectId = null;
        ModuleId? nextModuleId = null;
        PeriodId? nextPeriodId = null;
        ProgramId? nextProgramId = null;
        ProfessorId? nextProfessorId = null;
        Cut? nextCutEntity = null;

        if (currentCut.CutNumber < 3)
        {
            // Siguiente corte de la misma materia
            var nextCutNumber = currentCut.CutNumber + 1;
            nextCutEntity = await _cutRepository.GetBySubjectIdAndNumberAsync(completedSession.SubjectId, nextCutNumber);
            if (nextCutEntity != null)
            {
                nextCutId = nextCutEntity.Id;
                nextSubjectId = completedSession.SubjectId;
                nextModuleId = completedSession.ModuleId;
                nextPeriodId = completedSession.PeriodId;
                nextProgramId = completedSession.ProgramId;
                // Mantener el mismo profesor para la misma materia
                nextProfessorId = completedSession.ProfessorId;
            }
        }
        else
        {
            // Corte 3 completado, pasar a siguiente materia
            var currentSubjectNumber = currentSubject.SubjectNumber;
            var nextSubjectNumber = currentSubjectNumber + 1;
            var nextSubject = await _subjectRepository.GetByModuleIdAndNumber(completedSession.ModuleId, nextSubjectNumber);

            if (nextSubject != null)
            {
                // Hay siguiente materia en el mismo módulo
                nextCutEntity = await _cutRepository.GetBySubjectIdAndNumberAsync(nextSubject.Id, 1);
                if (nextCutEntity != null)
                {
                    nextCutId = nextCutEntity.Id;
                    nextSubjectId = nextSubject.Id;
                    nextModuleId = completedSession.ModuleId;
                    nextPeriodId = completedSession.PeriodId;
                    nextProgramId = completedSession.ProgramId;
                    // Obtener el profesor para la nueva materia (simplificado, debería buscar en ProfessorSubject)
                    nextProfessorId = completedSession.ProfessorId; // Por ahora mantener el mismo, debería buscar el correcto
                }
            }
            else
            {
                // No hay siguiente materia, pasar a siguiente módulo
                var currentModuleNumber = currentModule.ModuleNumber;
                var nextModuleNumber = currentModuleNumber + 1;
                var nextModule = await _moduleRepository.GetByPeriodIdAndNumber(completedSession.PeriodId, nextModuleNumber);

                if (nextModule != null)
                {
                    // Hay siguiente módulo en el mismo periodo
                    var firstSubject = await _subjectRepository.GetByModuleIdAndNumber(nextModule.Id, 1);
                    if (firstSubject != null)
                    {
                        nextCutEntity = await _cutRepository.GetBySubjectIdAndNumberAsync(firstSubject.Id, 1);
                        if (nextCutEntity != null)
                        {
                            nextCutId = nextCutEntity.Id;
                            nextSubjectId = firstSubject.Id;
                            nextModuleId = nextModule.Id;
                            nextPeriodId = completedSession.PeriodId;
                            nextProgramId = completedSession.ProgramId;
                            nextProfessorId = completedSession.ProfessorId; // Debería buscar el correcto
                        }
                    }
                }
            }
        }

        if (nextCutId == null)
        {
            // No hay siguiente evaluación, el estudiante ha completado todo
            return Error.NotFound("AcademicProgression.NoMoreEvaluations", "No hay más evaluaciones programadas para este estudiante.");
        }

        // Buscar la inscripción del estudiante para el siguiente contexto académico
        var studentEnrollmentSpec = new Domain.Specifications.BaseSpecification<StudentEnrollment>(se =>
            se.StudentId == studentId &&
            se.ProgramId == nextProgramId &&
            se.PeriodId == nextPeriodId &&
            se.ModuleId == nextModuleId &&
            (se.SubjectId == null || se.SubjectId == nextSubjectId) &&
            !se.IsDeleted);
        
        var studentEnrollments = await _studentEnrollmentRepository.FindAsync(studentEnrollmentSpec);
        var studentEnrollment = studentEnrollments.FirstOrDefault();
        
        if (studentEnrollment == null)
        {
            return Domain.DomainErrors.Errors.StudentEnrollment.NotFound;
        }

        // Buscar la asignación del profesor para la siguiente asignatura
        var professorSubject = await _professorSubjectRepository.GetByProfessorIdAndSubjectId(
            nextProfessorId!,
            nextSubjectId!);

        if (professorSubject == null || professorSubject.IsDeleted)
        {
            return Domain.DomainErrors.Errors.ProfessorSubject.NotFound;
        }

        // Verificar que la asignatura del profesor coincide con la asignatura de la inscripción
        if (studentEnrollment.SubjectId == null || studentEnrollment.SubjectId != professorSubject.SubjectId)
        {
            return Domain.DomainErrors.Errors.EvaluationSession.SubjectMismatch;
        }

        // Verificar si ya existe una sesión para esta combinación
        var existingSession = await _evaluationSessionRepository.GetByStudentAndAcademicContext(
            studentId,
            nextProgramId!,
            nextPeriodId!,
            nextModuleId!,
            nextSubjectId!,
            nextCutId);

        if (existingSession != null)
        {
            return existingSession;
        }

        // Crear nueva sesión de evaluación usando relaciones prevalidadas
        var evaluationSessionResult = EvaluationSession.Create(
            new EvaluationSessionId(Guid.NewGuid()),
            studentEnrollment.Id,
            professorSubject.Id,
            nextCutId,
            studentEnrollment.StudentId,
            studentEnrollment.ProgramId,
            studentEnrollment.PeriodId,
            studentEnrollment.ModuleId,
            professorSubject.SubjectId,
            professorSubject.ProfessorId);

        if (evaluationSessionResult.IsError)
        {
            return evaluationSessionResult.Errors;
        }

        var newSession = evaluationSessionResult.Value;

        // Buscar horario programado para el siguiente corte
        // Si no existe, la sesión se crea sin programar y se programará cuando se cree el horario
        if (nextCutEntity != null)
        {
            // Obtener el subject correspondiente para el siguiente corte
            var nextSubject = await _subjectRepository.GetById(nextCutEntity.SubjectId);
            if (nextSubject == null)
            {
                return Domain.DomainErrors.Errors.Subject.NotFound;
            }
            
            var subjectOrder = nextSubject.SubjectNumber;

            // Buscar el horario programado para el siguiente corte
            var nextCutSchedule = await _shiftScheduleRepository.GetByShiftIdAndSubjectOrderAndCutId(
                student.ShiftId,
                subjectOrder,
                nextCutId);

            // Si existe horario programado, programar la sesión
            if (nextCutSchedule != null)
            {
                var evaluationWindow = nextCutSchedule.CalculateEvaluationWindow();
                newSession.ScheduleEvaluation(evaluationWindow.StartUtc, evaluationWindow.EndUtc);
            }
            // Si no existe horario, la sesión se crea sin programar (ScheduledDateTime = null)
            // Se programará automáticamente cuando se cree el horario para ese corte
        }

        _evaluationSessionRepository.Add(newSession);
        await _unitOfWork.SaveChangesAsync();

        return newSession;
    }

    public async Task<bool> HasCompletedEvaluation(
        StudentId studentId,
        ProgramId programId,
        PeriodId periodId,
        ModuleId moduleId,
        SubjectId subjectId,
        CutId cutId)
    {
        var session = await _evaluationSessionRepository.GetByStudentAndAcademicContext(
            studentId,
            programId,
            periodId,
            moduleId,
            subjectId,
            cutId);

        return session != null && session.Status == EvaluationSessionStatus.Completed;
    }
}

