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

        var student = new Student
        {
            Id = new StudentId(Guid.NewGuid()),
            ShiftId = new ShiftId(request.ShiftId),
            Document = request.Document,
            PhoneNumber = request.PhoneNumber,
            FullName = request.FullName
        };

        _studentRepository.Add(student);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return student.Id.Value;
    }
}
