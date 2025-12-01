using Domain.Abstractions;
using Domain.Entities.Students;
using Domain.Entities.Cuts;
using Domain.Entities.EvaluationSessions;
using Domain.DomainErrors;
using ErrorOr;
using MediatR;

namespace Application.UseCase.Evaluations.Queries.CheckAvailability;

public class CheckEvaluationAvailabilityQueryHandler : IRequestHandler<CheckEvaluationAvailabilityQuery, ErrorOr<CheckEvaluationAvailabilityResponse>>
{
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly ICutRepository _cutRepository;

    public CheckEvaluationAvailabilityQueryHandler(
        IEvaluationSessionRepository evaluationSessionRepository,
        IStudentRepository studentRepository,
        ICutRepository cutRepository)
    {
        _evaluationSessionRepository = evaluationSessionRepository;
        _studentRepository = studentRepository;
        _cutRepository = cutRepository;
    }

    public async Task<ErrorOr<CheckEvaluationAvailabilityResponse>> Handle(CheckEvaluationAvailabilityQuery request, CancellationToken cancellationToken)
    {
        var student = await _studentRepository.GetById(new StudentId(request.StudentId));
        if (student == null)
        {
            return Errors.Student.NotFound;
        }

        var cut = await _cutRepository.GetById(new CutId(request.CutId));
        if (cut == null)
        {
            return Errors.Cut.NotFound;
        }

        // Buscar la sesión de evaluación actual para este estudiante
        var session = await _evaluationSessionRepository.GetCurrentSessionForStudent(new StudentId(request.StudentId));

        // Verificar que la sesión corresponde al corte solicitado
        if (session == null || session.CutId.Value != request.CutId)
        {
            return new CheckEvaluationAvailabilityResponse(
                IsAvailable: false,
                ScheduledDateTime: null,
                Message: "No se encontró una sesión de evaluación programada para este estudiante y corte.");
        }

        // Validar acceso
        var validationResult = session.ValidateAccess(DateTime.UtcNow);
        if (validationResult.IsError)
        {
            return new CheckEvaluationAvailabilityResponse(
                IsAvailable: false,
                ScheduledDateTime: session.ScheduledDateTime,
                Message: validationResult.FirstError.Description);
        }

        return new CheckEvaluationAvailabilityResponse(
            IsAvailable: true,
            ScheduledDateTime: session.ScheduledDateTime,
            Message: "La evaluación está disponible.");
    }
}

