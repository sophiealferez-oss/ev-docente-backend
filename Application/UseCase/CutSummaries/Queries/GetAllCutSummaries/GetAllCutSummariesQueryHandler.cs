using Application.Common.Responses;
using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Entities.CutSummaries;
using Domain.Entities.Cuts;
using Domain.Entities.Professors;
using Domain.Entities.Subjects;
using Domain.Entities.Modules;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Extensions;
using Domain.Specifications;
using System.Linq.Expressions;

namespace Application.UseCase.CutSummaries.Queries.GetAllCutSummaries;

public class GetAllCutSummariesQueryHandler : IRequestHandler<GetAllCutSummariesQuery, PaginatedList<CutSummaryResponse>>
{
    private readonly ICutSummaryRepository _cutSummaryRepository;
    private readonly ICutRepository _cutRepository;
    private readonly IProfessorRepository _professorRepository;
    private readonly ISubjectRepository _subjectRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly IProgramRepository _programRepository;
    private readonly IPeriodRepository _periodRepository;

    public GetAllCutSummariesQueryHandler(
        ICutSummaryRepository cutSummaryRepository,
        ICutRepository cutRepository,
        IProfessorRepository professorRepository,
        ISubjectRepository subjectRepository,
        IModuleRepository moduleRepository,
        IProgramRepository programRepository,
        IPeriodRepository periodRepository)
    {
        _cutSummaryRepository = cutSummaryRepository;
        _cutRepository = cutRepository;
        _professorRepository = professorRepository;
        _subjectRepository = subjectRepository;
        _moduleRepository = moduleRepository;
        _programRepository = programRepository;
        _periodRepository = periodRepository;
    }

    public async Task<PaginatedList<CutSummaryResponse>> Handle(GetAllCutSummariesQuery request, CancellationToken cancellationToken)
    {
        var filters = request.Filters ?? new FilterParameters();
        Expression<Func<CutSummary, bool>> predicate = cs => true;

        // Since CutSummary doesn't have IsDeleted property, we don't apply state filter

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var searchTerm = filters.Search.Trim().ToLower();
            predicate = predicate.And(cs => cs.SummaryValue.ToLower().Contains(searchTerm));
        }

        if (filters.ModuleSubjectId.HasValue)
        {
            predicate = predicate.And(cs => cs.ModuleSubjectId.Value == filters.ModuleSubjectId.Value);
        }

        if (filters.ProfessorId.HasValue)
        {
            predicate = predicate.And(cs => cs.ProfessorId.Value == filters.ProfessorId.Value);
        }


        var countSpec = new BaseSpecification<CutSummary>(predicate);
        var totalCount = await _cutSummaryRepository.CountAsync(countSpec);

        var dataSpec = new BaseSpecification<CutSummary>(predicate);
        dataSpec.AddInclude(cs => cs.Cut);
        dataSpec.AddInclude(cs => cs.Professor);
        dataSpec.AddInclude(cs => cs.ModuleSubject);
        dataSpec.AddInclude(cs => cs.ModuleSubject.Subject);
        dataSpec.AddInclude(cs => cs.Module);
        dataSpec.AddInclude(cs => cs.Program);
        dataSpec.AddInclude(cs => cs.Period);
        dataSpec.AddOrderBy(cs => cs.CreatedAt);
        dataSpec.ApplyPaging(
            (request.Pagination.Page - 1) * request.Pagination.PageSize,
            request.Pagination.PageSize);

        var cutSummaries = await _cutSummaryRepository.FindAsync(dataSpec);

        var cutSummaryResponses = cutSummaries.Select(MapToResponse).ToList();

        return new PaginatedList<CutSummaryResponse>(
            cutSummaryResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }

    private static CutSummaryResponse MapToResponse(CutSummary cutSummary)
    {
        return new CutSummaryResponse(
            cutSummary.Id.Value,
            cutSummary.CutId.Value,
            cutSummary.ProfessorId.Value,
            cutSummary.ModuleSubjectId.Value,
            cutSummary.ModuleId.Value,
            cutSummary.ProgramId.Value,
            cutSummary.PeriodId.Value,
            cutSummary.SummaryValue,
            cutSummary.AverageScore,
            cutSummary.TotalEvaluations,
            cutSummary.TotalTokens,
            cutSummary.CreatedAt,
            cutSummary.Cut != null ? new CutResponse(
                cutSummary.Cut.Id.Value,
                cutSummary.Cut.CutNumber,
                cutSummary.Cut.ActiveFrom ?? DateTime.MinValue,
                cutSummary.Cut.ActiveUntil ?? DateTime.MinValue,
                cutSummary.Cut.Status == "Closed",
                cutSummary.Cut.IsDeleted
            ) : null,
            cutSummary.Professor != null ? new ProfessorResponse(
                cutSummary.Professor.Id.Value,
                cutSummary.Professor.Document,
                cutSummary.Professor.FullName,
                cutSummary.Professor.Email,
                null, // PhoneNumber property doesn't exist in Professor entity
                cutSummary.Professor.IsDeleted
            ) : null,
            cutSummary.ModuleSubject?.Subject != null ? new SubjectResponse(
                cutSummary.ModuleSubject.Subject.Id.Value,
                cutSummary.ModuleSubject.Subject.Name,
                cutSummary.ModuleSubject.Subject.IsDeleted
            ) : null,
            cutSummary.Module != null ? new ModuleResponse(
                cutSummary.Module.Id.Value,
                cutSummary.Module.ModuleNumber,
                null, // Name property doesn't exist in Module entity
                cutSummary.Module.IsDeleted
            ) : null,
            cutSummary.Program != null ? new ProgramResponse(
                cutSummary.Program.Id.Value,
                cutSummary.Program.Name,
                null, // Code property doesn't exist in Program entity
                cutSummary.Program.IsDeleted
            ) : null,
            cutSummary.Period != null ? new PeriodResponse(
                cutSummary.Period.Id.Value,
                cutSummary.Period.PeriodNumber,
                null, // Name property doesn't exist in Period entity
                cutSummary.Period.IsDeleted
            ) : null
        );
    }
}