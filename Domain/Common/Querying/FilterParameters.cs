namespace Domain.Common.Querying;

public class FilterParameters
{
    public string? Search { get; set; }
    public string? Code { get; set; }
    public string? Document { get; set; }
    public string? State { get; set; }
    public Guid? ProgramTypeId { get; set; }
    public Guid? ProgramId { get; set; }
    public Guid? PeriodId { get; set; }
    public Guid? ModuleId { get; set; }
    public Guid? SubjectId { get; set; }
    public Guid? ModuleSubjectId { get; set; }
    public Guid? ProfessorId { get; set; }
    public Guid? StudentId { get; set; }
    public Guid? ShiftId { get; set; }
}

