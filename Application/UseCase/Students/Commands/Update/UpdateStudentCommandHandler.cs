using Domain.Entities.Students;
using Domain.Entities.Shifts;
using Domain.DomainErrors;

namespace Application.UseCase.Students.Commands.Update;

public class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, ErrorOr<Unit>>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateStudentCommandHandler(IStudentRepository studentRepository, IShiftRepository shiftRepository, IUnitOfWork unitOfWork)
    {
        _studentRepository = studentRepository;
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _studentRepository.GetById(new StudentId(request.Id));
        if (student is null)
        {
            return Errors.Student.NotFound;
        }

        var shift = await _shiftRepository.GetById(new ShiftId(request.ShiftId));
        if (shift is null)
        {
            return Errors.Shift.NotFound;
        }

        if (!string.IsNullOrEmpty(request.PhoneNumber))
        {
            var existingStudent = await _studentRepository.GetByPhoneNumber(request.PhoneNumber);
            if (existingStudent is not null && existingStudent.Id != student.Id)
            {
                return Errors.Student.AlreadyExists;
            }
        }

        student.Update(
            new ShiftId(request.ShiftId), 
            request.Document, 
            request.PhoneNumber
        );

        _studentRepository.Update(student);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
