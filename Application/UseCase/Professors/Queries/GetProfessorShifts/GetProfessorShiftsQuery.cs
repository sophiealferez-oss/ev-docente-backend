using Domain.Common.Querying;
using ErrorOr;

namespace Application.UseCase.Professors.Queries.GetProfessorShifts;

public class GetProfessorShiftsQuery : IRequest<ErrorOr<PaginatedList<ProfessorShiftResponse>>>
{
    public PaginationParameters Pagination { get; set; } = new();
    public FilterParameters Filters { get; set; } = new();
}

public class ProfessorShiftResponse
{
    public Guid Id { get; set; }
    public Guid ProfessorId { get; set; }
    public Guid ShiftId { get; set; }
    public string? ProfessorFullName { get; set; }
    public string? ShiftName { get; set; }
}