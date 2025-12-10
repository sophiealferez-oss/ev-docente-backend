
using Domain.Abstractions;
using Domain.DomainErrors;
using Domain.Entities.StudentEnrollments;
using MediatR;

namespace Application.UseCase.StudentEnrollments.Queries.GetById;

public class GetStudentEnrollmentByIdQueryHandler : IRequestHandler<GetStudentEnrollmentByIdQuery, ErrorOr<StudentEnrollmentResponse>>
{
    private readonly IStudentEnrollmentRepository _studentEnrollmentRepository;

    public GetStudentEnrollmentByIdQueryHandler(IStudentEnrollmentRepository studentEnrollmentRepository)
    {
        _studentEnrollmentRepository = studentEnrollmentRepository;
    }

    public async Task<ErrorOr<StudentEnrollmentResponse>> Handle(GetStudentEnrollmentByIdQuery request, CancellationToken cancellationToken)
    {
        var enrollment = await _studentEnrollmentRepository.GetById(new StudentEnrollmentId(request.Id));

        if (enrollment is null || enrollment.IsDeleted)
        {
            return Errors.StudentEnrollment.NotFound;
        }

        return new StudentEnrollmentResponse(
            enrollment.Id.Value,
            enrollment.StudentId.Value,
            enrollment.ProgramId.Value,
            enrollment.PeriodId.Value,
            enrollment.ModuleId.Value,
            enrollment.ModuleSubjectId?.Value,
            enrollment.EnrolledAt,
            enrollment.IsDeleted,
            enrollment.DeletedAt
        );
    }
}
