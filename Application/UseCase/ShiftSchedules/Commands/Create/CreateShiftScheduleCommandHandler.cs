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
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.ModuleSubjects;
using Domain.Entities.Students;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Entities.Modules;
using Domain.Entities.Professors;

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

        var classStartUtc = BogotaTimeZoneHelper.ConvertLocalToUtc(request.ClassStartTime);
        var classEndUtc = BogotaTimeZoneHelper.ConvertLocalToUtc(request.ClassEndTime);

        if (classStartUtc >= classEndUtc)
        {
            return Errors.ShiftSchedule.InvalidTimeRange;
        }

        var existingSchedule = await _shiftScheduleRepository.GetByShiftIdAndSubjectOrder(
            new ShiftId(request.ShiftId),
            request.SubjectOrder,
            request.ScheduledDate);

        if (existingSchedule != null && !existingSchedule.IsDeleted)
        {
            return Errors.ShiftSchedule.AlreadyExists;
        }

        var duplicateTimeSchedule = await _shiftScheduleRepository.GetDuplicateTimeSchedule(
            new ShiftId(request.ShiftId),
            request.ScheduledDate,
            classStartUtc,
            classEndUtc);

        if (duplicateTimeSchedule != null)
        {
            return Errors.ShiftSchedule.DuplicateTimeSchedule;
        }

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

        return shiftSchedule.Id.Value;
    }

    private async Task<ErrorOr<List<EvaluationSession>>> BuildEvaluationSessionsForSchedule(
        ShiftSchedule shiftSchedule,
        Cut cut,
        CancellationToken cancellationToken)
    {
        var enrollments = await _studentEnrollmentRepository.GetActiveBySubjectAndShift(
            cut.ModuleSubjectId,
            shiftSchedule.ShiftId,
            cancellationToken);

        if (enrollments.Count == 0)
        {
            await ProgramUnscheduleSessionsForCut(shiftSchedule, cut, null, cancellationToken);
            return new List<EvaluationSession>();
        }

        var professorSubject = await _professorSubjectRepository.GetActiveByModuleSubjectId(
            cut.ModuleSubjectId,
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
                if (existingSession.ScheduledDateTime == null)
                {
                    existingSession.ScheduleEvaluation(evaluationWindow.StartUtc, evaluationWindow.EndUtc);
                }
                else
                {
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
                professorSubject.ModuleSubjectId,
                professorSubject.ProfessorId,
                enrollment.StudentShift.ShiftId);

            if (sessionResult.IsError)
            {
                return sessionResult.Errors;
            }

            var session = sessionResult.Value;
            session.ScheduleEvaluation(evaluationWindow.StartUtc, evaluationWindow.EndUtc);
            newSessions.Add(session);
        }

        await ProgramUnscheduleSessionsForCut(shiftSchedule, cut, enrollmentIds, cancellationToken);

        return newSessions;
    }

    private async Task ProgramUnscheduleSessionsForCut(
        ShiftSchedule shiftSchedule,
        Cut cut,
        HashSet<StudentEnrollmentId>? enrollmentIds = null,
        CancellationToken cancellationToken = default)
    {
        var allSessions = await _evaluationSessionRepository.GetByCutId(cut.Id, cancellationToken);
        var evaluationWindow = shiftSchedule.CalculateEvaluationWindow();

        foreach (var session in allSessions)
        {
            if (session.ScheduledDateTime != null)
            {
                continue;
            }

            if (enrollmentIds != null && !enrollmentIds.Contains(session.StudentEnrollmentId))
            {
                continue;
            }

            if (session.StudentEnrollment?.StudentShift.ShiftId != shiftSchedule.ShiftId)
            {
                continue;
            }

            session.ScheduleEvaluation(evaluationWindow.StartUtc, evaluationWindow.EndUtc);
        }
    }
}