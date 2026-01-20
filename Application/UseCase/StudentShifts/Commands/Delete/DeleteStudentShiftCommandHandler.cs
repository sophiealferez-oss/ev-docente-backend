using Domain.Abstractions;
using Domain.Entities;
using Domain.DomainErrors;
using Domain.ValueObjects;
using ErrorOr;
using MediatR;

namespace Application.UseCase.StudentShifts.Commands.Delete;

public class DeleteStudentShiftCommandHandler : IRequestHandler<DeleteStudentShiftCommand, ErrorOr<Unit>>
{
    private readonly IStudentShiftRepository _studentShiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteStudentShiftCommandHandler(
        IStudentShiftRepository studentShiftRepository,
        IUnitOfWork unitOfWork)
    {
        _studentShiftRepository = studentShiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteStudentShiftCommand request, CancellationToken cancellationToken)
    {
        var studentShift = await _studentShiftRepository.GetById(new StudentShiftId(request.Id));

        if (studentShift is null)
        {
            return Errors.StudentShift.NotFound;
        }

        _studentShiftRepository.Remove(studentShift);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}

