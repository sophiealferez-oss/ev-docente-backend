using Domain.Entities.Students;
using Domain.DomainErrors;

namespace Application.UseCase.Students.Commands.Delete;

public class DeleteStudentCommandHandler : IRequestHandler<DeleteStudentCommand, ErrorOr<Unit>>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteStudentCommandHandler(IStudentRepository studentRepository, IUnitOfWork unitOfWork)
    {
        _studentRepository = studentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _studentRepository.GetById(new StudentId(request.Id));

        if (student is null)
        {
            return Errors.Student.NotFound;
        }

        student.SoftDelete();

        _studentRepository.Update(student);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
