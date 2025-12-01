using Domain.DomainErrors;
using Domain.Entities.StudentEnrollments;

namespace Application.UseCase.StudentEnrollments.Commands.Delete;

public class DeleteStudentEnrollmentCommandHandler : IRequestHandler<DeleteStudentEnrollmentCommand, ErrorOr<Unit>>
{
    private readonly IStudentEnrollmentRepository _studentEnrollmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteStudentEnrollmentCommandHandler(IStudentEnrollmentRepository studentEnrollmentRepository, IUnitOfWork unitOfWork)
    {
        _studentEnrollmentRepository = studentEnrollmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteStudentEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var studentEnrollment = await _studentEnrollmentRepository.GetById(new StudentEnrollmentId(request.Id));

        if (studentEnrollment is null)
        {
            return Errors.StudentEnrollment.NotFound;
        }

        studentEnrollment.SoftDelete();
        _studentEnrollmentRepository.Update(studentEnrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
