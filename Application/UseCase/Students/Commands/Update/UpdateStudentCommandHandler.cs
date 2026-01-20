using Domain.Entities.Students;
using Domain.DomainErrors;

namespace Application.UseCase.Students.Commands.Update;

public class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, ErrorOr<Unit>>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateStudentCommandHandler(IStudentRepository studentRepository, IUnitOfWork unitOfWork)
    {
        _studentRepository = studentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _studentRepository.GetById(new StudentId(request.Id));
        if (student is null)
        {
            return Errors.Student.NotFound;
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
            request.Document,
            request.PhoneNumber
        );

        _studentRepository.Update(student);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
