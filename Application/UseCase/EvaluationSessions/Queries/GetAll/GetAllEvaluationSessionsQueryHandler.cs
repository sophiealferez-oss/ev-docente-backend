using Domain.Common.Querying;
using Domain.Entities.EvaluationSessions;
using Domain.Specifications;

namespace Application.UseCase.EvaluationSessions.Queries.GetAll;

public class GetAllEvaluationSessionsQueryHandler : IRequestHandler<GetAllEvaluationSessionsQuery, PaginatedList<EvaluationSessionResponse>>
{
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;

    public GetAllEvaluationSessionsQueryHandler(IEvaluationSessionRepository evaluationSessionRepository)
    {
        _evaluationSessionRepository = evaluationSessionRepository;
    }

    public async Task<PaginatedList<EvaluationSessionResponse>> Handle(GetAllEvaluationSessionsQuery request, CancellationToken cancellationToken)
    {
        // Si se proporciona un estado, filtramos por estado; de lo contrario, no filtramos por estado
        BaseSpecification<EvaluationSession> spec;
        if (!string.IsNullOrEmpty(request.Status))
        {
            spec = new BaseSpecification<EvaluationSession>(es => !es.IsDeleted && es.Status == request.Status);
        }
        else
        {
            spec = new BaseSpecification<EvaluationSession>(es => !es.IsDeleted);
        }

        // Ordenar por fecha de registro descendente para mostrar las más recientes primero
        spec.AddOrderByDescending(es => es.RegisteredAt);

        var totalCount = await _evaluationSessionRepository.CountAsync(spec);

        spec.ApplyPaging((request.Pagination.Page - 1) * request.Pagination.PageSize, request.Pagination.PageSize);

        var evaluationSessions = await _evaluationSessionRepository.FindAsync(spec);

        var evaluationSessionResponses = evaluationSessions.Select(es => new EvaluationSessionResponse(
            es.Id.Value,
            es.StudentId.Value,
            es.ProgramId.Value,
            es.PeriodId.Value,
            es.ModuleId.Value,
            es.ModuleSubjectId.Value,
            es.CutId.Value,
            es.ProfessorId.Value,
            es.RegisteredAt,
            es.ScheduledDateTime,
            es.Status,
            es.IsDeleted,
            es.Summary?.Value
        )).ToList();

        return new PaginatedList<EvaluationSessionResponse>(
            evaluationSessionResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}
