using Domain.Entities.Students;
using Domain.Entities.Shifts;
using Domain.DomainErrors;

namespace Application.UseCase.Students.Commands.Create;

public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, ErrorOr<Guid>>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateStudentCommandHandler(IStudentRepository studentRepository, IShiftRepository shiftRepository, IUnitOfWork unitOfWork)
    {
        _studentRepository = studentRepository;
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
    {
        var shift = await _shiftRepository.GetById(new ShiftId(request.ShiftId));
        if (shift is null)
        {
            return Errors.Shift.NotFound;
        }

        if (!string.IsNullOrEmpty(request.Document))
        {
            var existingStudent = await _studentRepository.GetByDocumentAsync(request.Document);
            if (existingStudent is not null)
            {
                return Errors.Student.AlreadyExists;
            }
        }

        if (!string.IsNullOrEmpty(request.PhoneNumber))
        {
            var existingStudent = await _studentRepository.GetByPhoneNumber(request.PhoneNumber);
            if (existingStudent is not null)
            {
                return Errors.Student.AlreadyExists;
            }
        }

        var studentResult = Student.Create(
            new StudentId(Guid.NewGuid()),
            new ShiftId(request.ShiftId),
            request.Document,
            request.PhoneNumber,
            request.FullName
        );

        if (studentResult.IsError)
        {
            return studentResult.Errors;
        }

        var student = studentResult.Value;

        _studentRepository.Add(student);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return student.Id.Value;
    }
}
