using Application.Common.Responses;
using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Entities.SubjectSummaries;
using Domain.Entities.Subjects;
using Domain.Entities.Professors;
using Domain.Entities.Modules;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Entities.CutSummaries;
using Domain.Extensions;
using Domain.Specifications;
using System.Linq.Expressions;
using Domain.Entities.ModuleSubjects;

namespace Application.UseCase.SubjectSummaries.Queries.GetAllSubjectSummaries;

public class GetAllSubjectSummariesQueryHandler : IRequestHandler<GetAllSubjectSummariesQuery, PaginatedList<SubjectSummaryResponse>>
{
    private readonly ISubjectSummaryRepository _subjectSummaryRepository;
    // private readonly ISubjectRepository _subjectRepository; // No longer directly used
    private readonly IProfessorRepository _professorRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly IProgramRepository _programRepository;
    private readonly IPeriodRepository _periodRepository;
    private readonly ICutSummaryRepository _cutSummaryRepository;

    public GetAllSubjectSummariesQueryHandler(
        ISubjectSummaryRepository subjectSummaryRepository,
        ISubjectRepository subjectRepository, // Still injected, but not directly used in this handler
        IProfessorRepository professorRepository,
        IModuleRepository moduleRepository,
        IProgramRepository programRepository,
        IPeriodRepository periodRepository,
        ICutSummaryRepository cutSummaryRepository)
    {
        _subjectSummaryRepository = subjectSummaryRepository;
        _professorRepository = professorRepository;
        _moduleRepository = moduleRepository;
        _programRepository = programRepository;
        _periodRepository = periodRepository;
        _cutSummaryRepository = cutSummaryRepository;
    }

    public async Task<PaginatedList<SubjectSummaryResponse>> Handle(GetAllSubjectSummariesQuery request, CancellationToken cancellationToken)
    {
        var filters = request.Filters ?? new SubjectSummaryFilterParameters();
        Expression<Func<SubjectSummary, bool>> predicate = ss => true;

        // Since SubjectSummary doesn't have IsDeleted property, we don't apply state filter

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var searchTerm = filters.Search.Trim().ToLower();
            predicate = predicate.And(ss => ss.FinalSummaryValue.ToLower().Contains(searchTerm));
        }

        if (filters.ModuleSubjectId.HasValue)
        {
            predicate = predicate.And(ss => ss.ModuleSubjectId.Value == filters.ModuleSubjectId.Value);
        }
        
        if (filters.ProfessorId.HasValue)
        {
            predicate = predicate.And(ss => ss.ProfessorId.Value == filters.ProfessorId.Value);
        }
        
        if (filters.ModuleId.HasValue)
        {
            predicate = predicate.And(ss => ss.ModuleId.Value == filters.ModuleId.Value);
        }
        
        if (filters.ProgramId.HasValue)
        {
            predicate = predicate.And(ss => ss.ProgramId.Value == filters.ProgramId.Value);
        }
        
        if (filters.PeriodId.HasValue)
        {
            predicate = predicate.And(ss => ss.PeriodId.Value == filters.PeriodId.Value);
        }


        var countSpec = new BaseSpecification<SubjectSummary>(predicate);
        var totalCount = await _subjectSummaryRepository.CountAsync(countSpec);

        var dataSpec = new BaseSpecification<SubjectSummary>(predicate);
        dataSpec.AddInclude(ss => ss.ModuleSubject);
        dataSpec.AddInclude(ss => ss.Professor);
        dataSpec.AddInclude(ss => ss.Module);
        dataSpec.AddInclude(ss => ss.Program);
        dataSpec.AddInclude(ss => ss.Period);
        dataSpec.AddOrderBy(ss => ss.CreatedAt);
        dataSpec.ApplyPaging(
            (request.Pagination.Page - 1) * request.Pagination.PageSize,
            request.Pagination.PageSize);

        var subjectSummaries = await _subjectSummaryRepository.FindAsync(dataSpec);

        var subjectSummaryResponses = await Task.WhenAll(subjectSummaries.Select(async ss => await MapToResponse(ss)));

        return new PaginatedList<SubjectSummaryResponse>(
            subjectSummaryResponses.ToList(),
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }

    private async Task<SubjectSummaryResponse> MapToResponse(SubjectSummary subjectSummary)
    {
        CutSummaryForSubjectResponse? cutSummary1 = null;
        CutSummaryForSubjectResponse? cutSummary2 = null;
        CutSummaryForSubjectResponse? cutSummary3 = null;

        if (subjectSummary.CutSummary1Id != null)
        {
            var cutSummary = await _cutSummaryRepository.GetByIdAsync(subjectSummary.CutSummary1Id);
            if (cutSummary != null)
            {
                cutSummary1 = new CutSummaryForSubjectResponse(
                    cutSummary.Id.Value,
                    cutSummary.CutId.Value,
                    cutSummary.ProfessorId.Value,
                    cutSummary.ModuleSubjectId.Value,
                    cutSummary.ModuleId.Value,
                    cutSummary.ProgramId.Value,
                    cutSummary.PeriodId.Value,
                    cutSummary.SummaryValue,
                    cutSummary.TotalTokens,
                    cutSummary.CreatedAt
                );
            }
        }

        if (subjectSummary.CutSummary2Id != null)
        {
            var cutSummary = await _cutSummaryRepository.GetByIdAsync(subjectSummary.CutSummary2Id);
            if (cutSummary != null)
            {
                cutSummary2 = new CutSummaryForSubjectResponse(
                    cutSummary.Id.Value,
                    cutSummary.CutId.Value,
                    cutSummary.ProfessorId.Value,
                    cutSummary.ModuleSubjectId.Value,
                    cutSummary.ModuleId.Value,
                    cutSummary.ProgramId.Value,
                    cutSummary.PeriodId.Value,
                    cutSummary.SummaryValue,
                    cutSummary.TotalTokens,
                    cutSummary.CreatedAt
                );
            }
        }

        if (subjectSummary.CutSummary3Id != null)
        {
            var cutSummary = await _cutSummaryRepository.GetByIdAsync(subjectSummary.CutSummary3Id);
            if (cutSummary != null)
            {
                cutSummary3 = new CutSummaryForSubjectResponse(
                    cutSummary.Id.Value,
                    cutSummary.CutId.Value,
                    cutSummary.ProfessorId.Value,
                    cutSummary.ModuleSubjectId.Value,
                    cutSummary.ModuleId.Value,
                    cutSummary.ProgramId.Value,
                    cutSummary.PeriodId.Value,
                    cutSummary.SummaryValue,
                    cutSummary.TotalTokens,
                    cutSummary.CreatedAt
                );
            }
        }

        return new SubjectSummaryResponse(
            subjectSummary.Id.Value,
            subjectSummary.ModuleSubjectId.Value,
            subjectSummary.ProfessorId.Value,
            subjectSummary.ModuleId.Value,
            subjectSummary.ProgramId.Value,
            subjectSummary.PeriodId.Value,
            subjectSummary.CutSummary1Id?.Value,
            subjectSummary.CutSummary2Id?.Value,
            subjectSummary.CutSummary3Id?.Value,
            subjectSummary.FinalSummaryValue,
            subjectSummary.TotalTokens,
            subjectSummary.CreatedAt,
            subjectSummary.ModuleSubject?.Subject != null ? new SubjectResponse(
                subjectSummary.ModuleSubject.Subject.Id.Value,
                subjectSummary.ModuleSubject.Subject.Name,
                subjectSummary.ModuleSubject.Subject.IsDeleted
            ) : null,
            subjectSummary.Professor != null ? new ProfessorResponse(
                subjectSummary.Professor.Id.Value,
                subjectSummary.Professor.Document,
                subjectSummary.Professor.FullName,
                null, 
                null, 
                subjectSummary.Professor.IsDeleted
            ) : null,
            subjectSummary.Module != null ? new ModuleResponse(
                subjectSummary.Module.Id.Value,
                subjectSummary.Module.ModuleNumber,
                null, 
                subjectSummary.Module.IsDeleted
            ) : null,
            subjectSummary.Program != null ? new ProgramResponse(
                subjectSummary.Program.Id.Value,
                subjectSummary.Program.Name,
                null, 
                subjectSummary.Program.IsDeleted
            ) : null,
            subjectSummary.Period != null ? new PeriodResponse(
                subjectSummary.Period.Id.Value,
                subjectSummary.Period.PeriodNumber,
                null, 
                subjectSummary.Period.IsDeleted
            ) : null,
            cutSummary1,
            cutSummary2,
            cutSummary3
        );
    }
}