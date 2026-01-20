using Domain.Entities;
using Domain.Entities.Students;
using Domain.Entities.Shifts;
using Domain.DomainErrors;

namespace Application.UseCase.Students.Commands.AddShiftToStudent;

public class AddShiftToStudentCommandHandler : IRequestHandler<AddShiftToStudentCommand, ErrorOr<Guid>>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddShiftToStudentCommandHandler(
        IStudentRepository studentRepository,
        IShiftRepository shiftRepository,
        IUnitOfWork unitOfWork)
    {
        _studentRepository = studentRepository;
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(AddShiftToStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _studentRepository.GetById(new StudentId(request.StudentId));
        if (student is null)
        {
            return Errors.Student.NotFound;
        }

        var shift = await _shiftRepository.GetById(new ShiftId(request.ShiftId));
        if (shift is null)
        {
            return Errors.Shift.NotFound;
        }

        var studentShift = StudentShift.Create(
            new StudentId(request.StudentId),
            new ShiftId(request.ShiftId)
        );

        // Verificar si ya existe esta relación
        var existingStudentShift = student.StudentShifts
            .FirstOrDefault(ss => ss.ShiftId == studentShift.ShiftId);

        if (existingStudentShift != null)
        {
            return Errors.StudentShift.AlreadyExists;
        }

        student.StudentShifts.Add(studentShift);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return student.Id.Value;
    }
}