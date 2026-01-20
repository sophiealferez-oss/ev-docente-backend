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
using Domain.Entities.ModuleSubjects;
using System.Threading.Tasks;
using System.Linq;

namespace Infrastructure.Services;

public class AcademicProgressionService : IAcademicProgressionService
{
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IStudentEnrollmentRepository _studentEnrollmentRepository;
    private readonly IProfessorSubjectRepository _professorSubjectRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly ICutRepository _cutRepository;
    private readonly IModuleSubjectRepository _moduleSubjectRepository;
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
        IModuleSubjectRepository moduleSubjectRepository,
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
        _moduleSubjectRepository = moduleSubjectRepository;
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
        var student = await _studentRepository.GetById(studentId);
        if (student == null)
        {
            return Domain.DomainErrors.Errors.Student.NotFound;
        }

        var currentCut = await _cutRepository.GetById(completedSession.CutId);
        if (currentCut == null)
        {
            return Domain.DomainErrors.Errors.Cut.NotFound;
        }

        var currentModuleSubject = await _moduleSubjectRepository.GetByIdAsync(completedSession.ModuleSubjectId);
        if (currentModuleSubject == null)
        {
            return Domain.DomainErrors.Errors.ModuleSubject.NotFound;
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

        CutId? nextCutId = null;
        ModuleSubjectId? nextModuleSubjectId = null;
        ModuleId? nextModuleId = null;
        PeriodId? nextPeriodId = null;
        ProgramId? nextProgramId = null;
        ProfessorId? nextProfessorId = null;
        Cut? nextCutEntity = null;

        if (currentCut.CutNumber < 3)
        {
            var nextCutNumber = currentCut.CutNumber + 1;
            nextCutEntity = await _cutRepository.GetByModuleSubjectIdAndNumberAsync(completedSession.ModuleSubjectId, nextCutNumber);
            if (nextCutEntity != null)
            {
                nextCutId = nextCutEntity.Id;
                nextModuleSubjectId = completedSession.ModuleSubjectId;
                nextModuleId = completedSession.ModuleId;
                nextPeriodId = completedSession.PeriodId;
                nextProgramId = completedSession.ProgramId;
                nextProfessorId = completedSession.ProfessorId;
            }
        }
        else
        {
            var currentSubjectNumber = currentModuleSubject.SubjectNumber;
            var nextSubjectNumber = currentSubjectNumber + 1;
            var nextModuleSubject = await _moduleSubjectRepository.GetByModuleIdAndSubjectNumber(completedSession.ModuleId, nextSubjectNumber);

            if (nextModuleSubject != null)
            {
                nextCutEntity = await _cutRepository.GetByModuleSubjectIdAndNumberAsync(nextModuleSubject.Id, 1);
                if (nextCutEntity != null)
                {
                    nextCutId = nextCutEntity.Id;
                    nextModuleSubjectId = nextModuleSubject.Id;
                    nextModuleId = completedSession.ModuleId;
                    nextPeriodId = completedSession.PeriodId;
                    nextProgramId = completedSession.ProgramId;
                    nextProfessorId = completedSession.ProfessorId;
                }
            }
            else
            {
                var currentModuleNumber = currentModule.ModuleNumber;
                var nextModuleNumber = currentModuleNumber + 1;
                var nextModule = await _moduleRepository.GetByPeriodIdAndNumber(completedSession.PeriodId, nextModuleNumber);

                if (nextModule != null)
                {
                    var firstModuleSubject = await _moduleSubjectRepository.GetByModuleIdAndSubjectNumber(nextModule.Id, 1);
                    if (firstModuleSubject != null)
                    {
                        nextCutEntity = await _cutRepository.GetByModuleSubjectIdAndNumberAsync(firstModuleSubject.Id, 1);
                        if (nextCutEntity != null)
                        {
                            nextCutId = nextCutEntity.Id;
                            nextModuleSubjectId = firstModuleSubject.Id;
                            nextModuleId = nextModule.Id;
                            nextPeriodId = completedSession.PeriodId;
                            nextProgramId = completedSession.ProgramId;
                            nextProfessorId = completedSession.ProfessorId;
                        }
                    }
                }
            }
        }

        if (nextCutId == null)
        {
            return Error.NotFound("AcademicProgression.NoMoreEvaluations", "No hay más evaluaciones programadas para este estudiante.");
        }

        var studentEnrollmentSpec = new Domain.Specifications.BaseSpecification<StudentEnrollment>(se =>
            se.StudentId == studentId &&
            se.ProgramId == nextProgramId &&
            se.PeriodId == nextPeriodId &&
            se.ModuleId == nextModuleId &&
            (se.ModuleSubjectId == null || se.ModuleSubjectId == nextModuleSubjectId) &&
            !se.IsDeleted);
        
        var studentEnrollments = await _studentEnrollmentRepository.FindAsync(studentEnrollmentSpec);
        var studentEnrollment = studentEnrollments.FirstOrDefault();
        
        if (studentEnrollment == null)
        {
            return Domain.DomainErrors.Errors.StudentEnrollment.NotFound;
        }

        var professorSubject = await _professorSubjectRepository.GetByProfessorIdAndModuleSubjectId(
            nextProfessorId!,
            nextModuleSubjectId!);

        if (professorSubject == null || professorSubject.IsDeleted)
        {
            return Domain.DomainErrors.Errors.ProfessorSubject.NotFound;
        }

        if (studentEnrollment.ModuleSubjectId == null || studentEnrollment.ModuleSubjectId != professorSubject.ModuleSubjectId)
        {
            return Domain.DomainErrors.Errors.EvaluationSession.SubjectMismatch;
        }

        var existingSession = await _evaluationSessionRepository.GetByStudentAndAcademicContext(
            studentId,
            nextProgramId!,
            nextPeriodId!,
            nextModuleId!,
            nextModuleSubjectId!,
            nextCutId);

        if (existingSession != null)
        {
            return existingSession;
        }

        var evaluationSessionResult = EvaluationSession.Create(
            new EvaluationSessionId(Guid.NewGuid()),
            studentEnrollment.Id,
            professorSubject.Id,
            nextCutId,
            studentEnrollment.StudentId,
            studentEnrollment.ProgramId,
            studentEnrollment.PeriodId,
            studentEnrollment.ModuleId,
            professorSubject.ModuleSubjectId,
            professorSubject.ProfessorId,
            studentEnrollment.StudentShift.ShiftId);

        if (evaluationSessionResult.IsError)
        {
            return evaluationSessionResult.Errors;
        }

        var newSession = evaluationSessionResult.Value;

        if (nextCutEntity != null)
        {
            var nextModuleSubject = await _moduleSubjectRepository.GetByIdAsync(nextCutEntity.ModuleSubjectId);
            if (nextModuleSubject == null)
            {
                return Domain.DomainErrors.Errors.ModuleSubject.NotFound;
            }
            
            var subjectOrder = nextModuleSubject.SubjectNumber;

            var nextCutSchedule = await _shiftScheduleRepository.GetByShiftIdAndSubjectOrderAndCutId(
                studentEnrollment.StudentShift.ShiftId,
                subjectOrder,
                nextCutId);

            if (nextCutSchedule != null)
            {
                var evaluationWindow = nextCutSchedule.CalculateEvaluationWindow();
                newSession.ScheduleEvaluation(evaluationWindow.StartUtc, evaluationWindow.EndUtc);
            }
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
        ModuleSubjectId moduleSubjectId,
        CutId cutId)
    {
        var session = await _evaluationSessionRepository.GetByStudentAndAcademicContext(
            studentId,
            programId,
            periodId,
            moduleId,
            moduleSubjectId,
            cutId);

        return session != null && session.Status == EvaluationSessionStatus.Completed;
    }
}