using Domain.DomainErrors;
using Domain.Entities.StudentEnrollments;
using Domain.Entities.Students;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Entities.Modules;
using Domain.Entities.Subjects;

namespace Application.UseCase.StudentEnrollments.Commands.Update;

public class UpdateStudentEnrollmentCommandHandler : IRequestHandler<UpdateStudentEnrollmentCommand, ErrorOr<Unit>>
{
    private readonly IStudentEnrollmentRepository _studentEnrollmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateStudentEnrollmentCommandHandler(IStudentEnrollmentRepository studentEnrollmentRepository, IUnitOfWork unitOfWork)
    {
        _studentEnrollmentRepository = studentEnrollmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateStudentEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var studentEnrollment = await _studentEnrollmentRepository.GetById(new StudentEnrollmentId(request.Id));

        if (studentEnrollment is null)
        {
            return Errors.StudentEnrollment.NotFound;
        }

        studentEnrollment.Update(
            new StudentId(request.StudentId),
            new ProgramId(request.ProgramId),
            new PeriodId(request.PeriodId),
            new ModuleId(request.ModuleId),
            request.SubjectId.HasValue ? new SubjectId(request.SubjectId.Value) : null
        );

        _studentEnrollmentRepository.Update(studentEnrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
