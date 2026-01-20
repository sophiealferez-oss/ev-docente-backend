using Domain.Entities.Students;
using Domain.DomainErrors;

namespace Application.UseCase.Students.Queries.GetById;

public class GetStudentByIdQueryHandler : IRequestHandler<GetStudentByIdQuery, ErrorOr<StudentResponse>>
{
    private readonly IStudentRepository _studentRepository;

    public GetStudentByIdQueryHandler(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<ErrorOr<StudentResponse>> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
    {
        var student = await _studentRepository.GetById(new StudentId(request.Id));

        if (student is null)
        {
            return Errors.Student.NotFound;
        }

        // Tomar la primera jornada del estudiante como referencia principal
        var shiftId = student.StudentShifts?.FirstOrDefault()?.ShiftId?.Value;

        return new StudentResponse(
            student.Id.Value,
            shiftId,
            student.Document,
            student.PhoneNumber,
            student.FullName,
            student.IsDeleted
        );
    }
}
