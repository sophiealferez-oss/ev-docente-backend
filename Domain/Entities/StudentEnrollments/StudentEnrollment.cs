using Domain.Entities.Students;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Entities.Modules;
using Domain.Entities.ModuleSubjects;
using Domain.Entities.Shifts;
using Domain.Primitives;
using Domain.ValueObjects;

namespace Domain.Entities.StudentEnrollments;

public sealed class StudentEnrollment : AggregateRoot<StudentEnrollmentId>
{
    public StudentId StudentId { get; private set; }
    public ProgramId ProgramId { get; private set; }
    public PeriodId PeriodId { get; private set; }
    public ModuleId ModuleId { get; private set; }
    public ModuleSubjectId? ModuleSubjectId { get; private set; }
    public StudentShiftId StudentShiftId { get; private set; }
    public DateTime EnrolledAt { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }


    public Student Student { get; private set; } = null!;
    public Program Program { get; private set; } = null!;
    public Period Period { get; private set; } = null!;
    public Module Module { get; private set; } = null!;
    public StudentShift StudentShift { get; private set; } = null!;
    public ModuleSubject? ModuleSubject { get; private set; }

    private StudentEnrollment() {
        StudentId = default!;
        ProgramId = default!;
        PeriodId = default!;
        ModuleId = default!;
        ModuleSubjectId = default!;
        StudentShiftId = default!;
    }

    public StudentEnrollment(StudentEnrollmentId id, StudentId studentId, ProgramId programId, PeriodId periodId, ModuleId moduleId, StudentShiftId studentShiftId, ModuleSubjectId? moduleSubjectId)
    : base(id)
    {
        StudentId = studentId;
        ProgramId = programId;
        PeriodId = periodId;
        ModuleId = moduleId;
        StudentShiftId = studentShiftId;
        ModuleSubjectId = moduleSubjectId;
        EnrolledAt = DateTime.UtcNow;
        IsDeleted = false;

    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }

    public void Update(StudentId studentId, ProgramId programId, PeriodId periodId, ModuleId moduleId, StudentShiftId studentShiftId, ModuleSubjectId? moduleSubjectId)
    {
        StudentId = studentId;
        ProgramId = programId;
        PeriodId = periodId;
        ModuleId = moduleId;
        StudentShiftId = studentShiftId;
        ModuleSubjectId = moduleSubjectId;
    }
}