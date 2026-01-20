using Domain.Abstractions;
using Domain.Entities;
using Domain.Entities.Students;
using Domain.Entities.Shifts;
using Domain.DomainErrors;
using Domain.ValueObjects;
using ErrorOr;
using MediatR;

namespace Application.UseCase.StudentShifts.Commands.Update;

public class UpdateStudentShiftCommandHandler : IRequestHandler<UpdateStudentShiftCommand, ErrorOr<Unit>>
{
    private readonly IStudentShiftRepository _studentShiftRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateStudentShiftCommandHandler(
        IStudentShiftRepository studentShiftRepository,
        IStudentRepository studentRepository,
        IShiftRepository shiftRepository,
        IUnitOfWork unitOfWork)
    {
        _studentShiftRepository = studentShiftRepository;
        _studentRepository = studentRepository;
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateStudentShiftCommand request, CancellationToken cancellationToken)
    {
        var studentShift = await _studentShiftRepository.GetById(new StudentShiftId(request.Id));

        if (studentShift is null)
        {
            return Errors.StudentShift.NotFound;
        }

        // Verificar que el estudiante existe
        var student = await _studentRepository.GetById(new StudentId(request.StudentId));
        if (student is null)
        {
            return Errors.Student.NotFound;
        }

        // Verificar que el turno existe
        var shift = await _shiftRepository.GetById(new ShiftId(request.ShiftId));
        if (shift is null)
        {
            return Errors.Shift.NotFound;
        }

        // Verificar que no existe ya esta relación (excluyendo el actual)
        var existingStudentShift = await _studentShiftRepository.GetByStudentIdAndShiftId(
            new StudentId(request.StudentId),
            new ShiftId(request.ShiftId));
        
        if (existingStudentShift is not null && existingStudentShift.Id != studentShift.Id)
        {
            return Errors.StudentShift.AlreadyExists;
        }

        studentShift.Update(
            new StudentId(request.StudentId),
            new ShiftId(request.ShiftId)
        );

        _studentShiftRepository.Update(studentShift);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}

