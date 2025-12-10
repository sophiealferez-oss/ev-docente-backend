using Domain.Abstractions;
using Domain.Entities.Students;
using Domain.DomainErrors;
using ErrorOr;
using MediatR;

namespace Application.UseCase.Evaluations.Queries.GetCurrentStatus;

public class GetCurrentStatusQueryHandler : IRequestHandler<GetCurrentStatusQuery, ErrorOr<GetCurrentStatusResponse>>
{
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IStudentRepository _studentRepository;

    public GetCurrentStatusQueryHandler(
        IEvaluationSessionRepository evaluationSessionRepository,
        IStudentRepository studentRepository)
    {
        _evaluationSessionRepository = evaluationSessionRepository;
        _studentRepository = studentRepository;
    }

    public async Task<ErrorOr<GetCurrentStatusResponse>> Handle(GetCurrentStatusQuery request, CancellationToken cancellationToken)
    {
        var student = await _studentRepository.GetById(new StudentId(request.StudentId));
        if (student == null)
        {
            return Errors.Student.NotFound;
        }

        var session = await _evaluationSessionRepository.GetCurrentSessionForStudent(new StudentId(request.StudentId));

        if (session == null)
        {
            return new GetCurrentStatusResponse(
                CurrentSessionId: null,
                CurrentCutNumber: null,
                CurrentSubjectName: null,
                NextEvaluationDateTime: null,
                Status: "No hay sesiones activas",
                Message: "No se encontró una sesión de evaluación activa para este estudiante.");
        }

        return new GetCurrentStatusResponse(
            CurrentSessionId: session.Id.Value,
            CurrentCutNumber: session.Cut?.CutNumber,
            CurrentSubjectName: session.ModuleSubject?.Subject?.Name,
            NextEvaluationDateTime: session.ScheduledDateTime,
            Status: session.Status,
            Message: session.ScheduledDateTime.HasValue && session.ScheduledDateTime.Value > DateTime.UtcNow
                ? $"Próxima evaluación programada para: {session.ScheduledDateTime.Value:yyyy-MM-dd HH:mm}"
                : session.ScheduledDateTime.HasValue
                    ? "La evaluación está disponible ahora."
                    : "La evaluación aún no ha sido programada.");
    }
}

