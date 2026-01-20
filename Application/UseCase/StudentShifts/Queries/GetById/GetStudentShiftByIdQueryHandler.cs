using Application.UseCase.StudentShifts.Queries.GetById;
using Domain.Abstractions;
using Domain.DomainErrors;
using Domain.ValueObjects;
using ErrorOr;
using MediatR;

namespace Application.UseCase.StudentShifts.Queries.GetById;

public class GetStudentShiftByIdQueryHandler : IRequestHandler<GetStudentShiftByIdQuery, ErrorOr<StudentShiftResponse>>
{
    private readonly IStudentShiftRepository _studentShiftRepository;

    public GetStudentShiftByIdQueryHandler(IStudentShiftRepository studentShiftRepository)
    {
        _studentShiftRepository = studentShiftRepository;
    }

    public async Task<ErrorOr<StudentShiftResponse>> Handle(GetStudentShiftByIdQuery request, CancellationToken cancellationToken)
    {
        var studentShift = await _studentShiftRepository.GetById(new StudentShiftId(request.Id));

        if (studentShift is null)
        {
            return Errors.StudentShift.NotFound;
        }

        return new StudentShiftResponse(
            studentShift.Id.Value,
            studentShift.StudentId.Value,
            studentShift.ShiftId.Value
        );
    }
}

