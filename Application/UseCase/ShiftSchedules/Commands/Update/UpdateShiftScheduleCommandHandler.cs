using Domain.Abstractions;
using Domain.Common.Time;
using Domain.Entities.Cuts;
using Domain.Entities.ShiftSchedules;
using Domain.DomainErrors;
using ErrorOr;
using MediatR;

namespace Application.UseCase.ShiftSchedules.Commands.Update;

public class UpdateShiftScheduleCommandHandler : IRequestHandler<UpdateShiftScheduleCommand, ErrorOr<Success>>
{
    private readonly IShiftScheduleRepository _shiftScheduleRepository;
    private readonly ICutRepository _cutRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateShiftScheduleCommandHandler(
        IShiftScheduleRepository shiftScheduleRepository,
        ICutRepository cutRepository,
        IUnitOfWork unitOfWork,
        IEvaluationSessionRepository evaluationSessionRepository,
        IStudentRepository studentRepository)
    {
        _shiftScheduleRepository = shiftScheduleRepository;
        _cutRepository = cutRepository;
        _unitOfWork = unitOfWork;
        _evaluationSessionRepository = evaluationSessionRepository;
        _studentRepository = studentRepository;
    }

    public async Task<ErrorOr<Success>> Handle(UpdateShiftScheduleCommand request, CancellationToken cancellationToken)
    {
        var shiftSchedule = await _shiftScheduleRepository.GetById(new ShiftScheduleId(request.Id));
        if (shiftSchedule == null || shiftSchedule.IsDeleted)
        {
            return Errors.ShiftSchedule.NotFound;
        }

        var startDateTimeUtc = BogotaTimeZoneHelper.ConvertLocalToUtc(request.ScheduledDate.ToDateTime(request.ClassStartTime));
        var endDateTimeUtc = BogotaTimeZoneHelper.ConvertLocalToUtc(request.ScheduledDate.ToDateTime(request.ClassEndTime));

        if (endDateTimeUtc <= startDateTimeUtc)
        {
            endDateTimeUtc = endDateTimeUtc.AddDays(1);
        }

        // Validar que el tiempo de inicio sea anterior al tiempo de fin
        if (startDateTimeUtc >= endDateTimeUtc)
        {
            return Errors.ShiftSchedule.InvalidTimeRange;
        }

        var classStartUtc = TimeOnly.FromDateTime(startDateTimeUtc);
        var classEndUtc = TimeOnly.FromDateTime(endDateTimeUtc);

        var targetCutId = request.CutId.HasValue
            ? new CutId(request.CutId.Value)
            : shiftSchedule.CutId;

        Cut? cut = null;
        if (targetCutId == shiftSchedule.CutId)
        {
            cut = shiftSchedule.Cut;
        }

        cut ??= await _cutRepository.GetById(targetCutId);

        if (cut is null)
        {
            return Errors.Cut.NotFound;
        }

        // if (!cut.IsActive)
        // {
        //     return Errors.Cut.NotActive;
        // }

        // Verificar si ya existe otro horario para este orden de materia en este turno (excluyendo el actual)
        var existingSchedule = await _shiftScheduleRepository.GetByShiftIdAndSubjectOrder(
            shiftSchedule.ShiftId,
            request.SubjectOrder,
            request.ScheduledDate);

        if (existingSchedule != null && existingSchedule.Id != shiftSchedule.Id && !existingSchedule.IsDeleted)
        {
            return Errors.ShiftSchedule.AlreadyExists;
        }

        // Verificar si existe un horario idéntico (mismo tiempo) en diferente orden (excluyendo el actual)
        var duplicateTimeSchedule = await _shiftScheduleRepository.GetDuplicateTimeSchedule(
            shiftSchedule.ShiftId,
            request.ScheduledDate,
            classStartUtc,
            classEndUtc,
            shiftSchedule.Id);

        if (duplicateTimeSchedule != null)
        {
            return Errors.ShiftSchedule.DuplicateTimeSchedule;
        }

        // Verificar si hay horarios que se solapan (excluyendo el actual)
        var overlappingSchedules = await _shiftScheduleRepository.GetOverlappingSchedules(
            shiftSchedule.ShiftId,
            request.ScheduledDate,
            classStartUtc,
            classEndUtc,
            shiftSchedule.Id);

        if (overlappingSchedules.Any())
        {
            return Errors.ShiftSchedule.OverlappingSchedule;
        }

        shiftSchedule.Update(
            request.ScheduledDate,
            request.SubjectOrder,
            classStartUtc,
            classEndUtc,
            request.EvaluationSendMinutesBefore,
            targetCutId);

        var studentsInShift = await _studentRepository.GetStudentsByShiftId(shiftSchedule.ShiftId, cancellationToken);
        var studentIds = studentsInShift.Select(s => s.Id).ToList();

        if (studentIds.Any())
        {
            var evaluationSessionsToUpdate = await _evaluationSessionRepository.GetSessionsByCutAndStudentIds(
                targetCutId,
                studentIds,
                cancellationToken);

            var (evaluationStartDate, evaluationEndDate) = shiftSchedule.CalculateEvaluationWindow();
            var expiresAtUtc = evaluationEndDate; // Correctly set expiresAtUtc to the evaluationEndDate

            foreach (var session in evaluationSessionsToUpdate)
            {
                session.ScheduleEvaluation(
                    evaluationStartDate,
                    expiresAtUtc);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}


