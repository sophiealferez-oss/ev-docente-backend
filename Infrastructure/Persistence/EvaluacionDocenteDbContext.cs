using System.Reflection;
using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.BaseQuestions;
using Domain.Entities.Programs;
using Domain.Entities.ProgramTypes;
using Domain.Entities.Cuts;
using Domain.Entities.CustomQuestionAnswers;
using Domain.Entities.CustomQuestions;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.Periods;
using Domain.Entities.Professors;
using Domain.Entities.ProfessorSubjects;
using Domain.Entities.Shifts;
using Domain.Entities.ShiftSchedules;
using Domain.Entities.StudentEnrollments;
using Domain.Entities.Students;
using Domain.Entities.Subjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Infrastructure.Persistence.ValueConverters;
using Domain.Primitives;
using Domain.Entities.Modules;
using Domain.Entities.OpenAI;
using Domain.Entities.CutSummaries;
using Domain.Entities.SubjectSummaries;
using Domain.Entities.ModuleSubjects;
using Domain.Entities;
using Domain.Entities.WhatsApp;
using Domain.Entities.Telegram;

namespace Infrastructure.Persistence;

public class EvaluacionDocenteDbContext : DbContext, IUnitOfWork
{
    public EvaluacionDocenteDbContext(DbContextOptions<EvaluacionDocenteDbContext> options) : base(options) { }

    public DbSet<ProgramType> ProgramTypes { get; set; } = null!;
    public DbSet<Program> Programs { get; set; } = null!;
    public DbSet<Period> Periods { get; set; } = null!;
    public DbSet<Domain.Entities.Modules.Module> Modules { get; set; } = null!;
    public DbSet<Subject> Subjects { get; set; } = null!;
    public DbSet<Shift> Shifts { get; set; } = null!;
    public DbSet<Professor> Professors { get; set; } = null!;
    public DbSet<Student> Students { get; set; } = null!;
    public DbSet<ProfessorSubject> ProfessorSubjects { get; set; } = null!;
    public DbSet<Cut> Cuts { get; set; } = null!;
    public DbSet<BaseQuestion> BaseQuestions { get; set; } = null!;
    public DbSet<StudentEnrollment> StudentEnrollments { get; set; } = null!;
    public DbSet<EvaluationSession> EvaluationSessions { get; set; } = null!;
    public DbSet<BaseQuestionAnswer> BaseQuestionAnswers { get; set; } = null!;
    public DbSet<CustomQuestion> CustomQuestions { get; set; } = null!;
    public DbSet<CustomQuestionAnswer> CustomQuestionAnswers { get; set; } = null!;
    public DbSet<AiUsageLog> AiUsageLogs { get; set; } = null!;
    public DbSet<ShiftSchedule> ShiftSchedules { get; set; } = null!;
    public DbSet<CutSummary> CutSummaries { get; set; } = null!;
    public DbSet<SubjectSummary> SubjectSummaries { get; set; } = null!;
    public DbSet<ModuleSubject> ModuleSubjects { get; set; } = null!;
    public DbSet<ProfessorShift> ProfessorShifts { get; set; } = null!;
    
    // WhatsApp
    public DbSet<WhatsAppMessage> WhatsAppMessages { get; set; } = null!;
    public DbSet<WhatsAppConversation> WhatsAppConversations { get; set; } = null!;

    // Telegram
    public DbSet<TelegramMessage> TelegramMessages { get; set; } = null!;
    public DbSet<TelegramConversation> TelegramConversations { get; set; } = null!;


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Índices adicionales que complementan los de las configuraciones específicas
        modelBuilder.Entity<EvaluationSession>()
            .HasIndex(es => es.StudentId)
            .HasDatabaseName("IX_EvalSession_StudentId");

        modelBuilder.Entity<EvaluationSession>()
            .HasIndex(es => new { es.StudentId, es.ModuleSubjectId, es.CutId, es.ProfessorId })
            .IsUnique(false)
            .HasDatabaseName("IX_EvalSession_Student_ModuleSubject_Cut_Prof");

        modelBuilder.Entity<StudentEnrollment>()
            .HasIndex(se => new { se.StudentId, se.ProgramId, se.PeriodId })
            .IsUnique(false)
            .HasDatabaseName("IX_StudentEnroll_Student_Program_Period");

        // Global query filters for soft delete - ensures deleted records are never returned
        modelBuilder.Entity<ProgramType>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Program>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Period>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Domain.Entities.Modules.Module>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Subject>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Shift>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Professor>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Student>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<ProfessorSubject>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Cut>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<BaseQuestion>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<StudentEnrollment>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<EvaluationSession>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<BaseQuestionAnswer>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<CustomQuestion>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<CustomQuestionAnswer>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<ModuleSubject>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<ShiftSchedule>().HasQueryFilter(e => !e.IsDeleted);

        ConfigureStronglyTypedIdConverters(modelBuilder);

        base.OnModelCreating(modelBuilder);
    }

    private static void ConfigureStronglyTypedIdConverters(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProgramType>().Property(pt => pt.Id).HasConversion(new StronglyTypedIdConverter<ProgramTypeId>());
        modelBuilder.Entity<Program>().Property(p => p.Id).HasConversion(new StronglyTypedIdConverter<ProgramId>());
        modelBuilder.Entity<Period>().Property(p => p.Id).HasConversion(new StronglyTypedIdConverter<PeriodId>());
        modelBuilder.Entity<Domain.Entities.Modules.Module>().Property(m => m.Id).HasConversion(new StronglyTypedIdConverter<ModuleId>());
        modelBuilder.Entity<Subject>().Property(s => s.Id).HasConversion(new StronglyTypedIdConverter<SubjectId>());
        modelBuilder.Entity<Shift>().Property(s => s.Id).HasConversion(new StronglyTypedIdConverter<ShiftId>());
        modelBuilder.Entity<Professor>().Property(p => p.Id).HasConversion(new StronglyTypedIdConverter<ProfessorId>());
        modelBuilder.Entity<Student>().Property(s => s.Id).HasConversion(new StronglyTypedIdConverter<StudentId>());
        modelBuilder.Entity<ProfessorSubject>().Property(ps => ps.Id).HasConversion(new StronglyTypedIdConverter<ProfessorSubjectId>());
        modelBuilder.Entity<Cut>().Property(c => c.Id).HasConversion(new StronglyTypedIdConverter<CutId>());
        modelBuilder.Entity<BaseQuestion>().Property(bq => bq.Id).HasConversion(new StronglyTypedIdConverter<BaseQuestionId>());
        modelBuilder.Entity<StudentEnrollment>().Property(se => se.Id).HasConversion(new StronglyTypedIdConverter<StudentEnrollmentId>());
        modelBuilder.Entity<EvaluationSession>().Property(es => es.Id).HasConversion(new StronglyTypedIdConverter<EvaluationSessionId>());
        modelBuilder.Entity<BaseQuestionAnswer>().Property(bqa => bqa.Id).HasConversion(new StronglyTypedIdConverter<BaseQuestionAnswerId>());
        modelBuilder.Entity<CustomQuestion>().Property(cq => cq.Id).HasConversion(new StronglyTypedIdConverter<CustomQuestionId>());
        modelBuilder.Entity<CustomQuestionAnswer>().Property(cqa => cqa.Id).HasConversion(new StronglyTypedIdConverter<CustomQuestionAnswerId>());
        modelBuilder.Entity<AiUsageLog>().Property(aul => aul.Id).HasConversion(new StronglyTypedIdConverter<AiUsageLogId>());
        modelBuilder.Entity<ShiftSchedule>().Property(ss => ss.Id).HasConversion(new StronglyTypedIdConverter<ShiftScheduleId>());
        modelBuilder.Entity<CutSummary>().Property(cs => cs.Id).HasConversion(new StronglyTypedIdConverter<CutSummaryId>());
        modelBuilder.Entity<SubjectSummary>().Property(ss => ss.Id).HasConversion(new StronglyTypedIdConverter<SubjectSummaryId>());
        modelBuilder.Entity<ModuleSubject>().Property(ms => ms.Id).HasConversion(new StronglyTypedIdConverter<ModuleSubjectId>());

        modelBuilder.Entity<Program>().Property(p => p.ProgramTypeId).HasConversion(new StronglyTypedIdConverter<ProgramTypeId>());
        modelBuilder.Entity<Period>().Property(p => p.ProgramId).HasConversion(new StronglyTypedIdConverter<ProgramId>());
        modelBuilder.Entity<Domain.Entities.Modules.Module>().Property(m => m.PeriodId).HasConversion(new StronglyTypedIdConverter<PeriodId>());
        modelBuilder.Entity<ProfessorSubject>().Property(ps => ps.ProfessorId).HasConversion(new StronglyTypedIdConverter<ProfessorId>());
        modelBuilder.Entity<ProfessorSubject>().Property(ps => ps.ModuleSubjectId).HasConversion(new StronglyTypedIdConverter<ModuleSubjectId>());
        modelBuilder.Entity<Cut>().Property(c => c.ModuleSubjectId).HasConversion(new StronglyTypedIdConverter<ModuleSubjectId>());
        modelBuilder.Entity<StudentEnrollment>().Property(se => se.StudentId).HasConversion(new StronglyTypedIdConverter<StudentId>());
        modelBuilder.Entity<StudentEnrollment>().Property(se => se.ProgramId).HasConversion(new StronglyTypedIdConverter<ProgramId>());
        modelBuilder.Entity<StudentEnrollment>().Property(se => se.PeriodId).HasConversion(new StronglyTypedIdConverter<PeriodId>());
        modelBuilder.Entity<StudentEnrollment>().Property(se => se.ModuleId).HasConversion(new StronglyTypedIdConverter<ModuleId>());
        modelBuilder.Entity<StudentEnrollment>().Property(se => se.ModuleSubjectId).HasConversion(new NullableStronglyTypedIdConverter<ModuleSubjectId>());
        modelBuilder.Entity<EvaluationSession>().Property(es => es.StudentId).HasConversion(new StronglyTypedIdConverter<StudentId>());
        modelBuilder.Entity<EvaluationSession>().Property(es => es.ProgramId).HasConversion(new StronglyTypedIdConverter<ProgramId>());
        modelBuilder.Entity<EvaluationSession>().Property(es => es.PeriodId).HasConversion(new StronglyTypedIdConverter<PeriodId>());
        modelBuilder.Entity<EvaluationSession>().Property(es => es.ModuleId).HasConversion(new StronglyTypedIdConverter<ModuleId>());
        modelBuilder.Entity<EvaluationSession>().Property(es => es.ModuleSubjectId).HasConversion(new StronglyTypedIdConverter<ModuleSubjectId>());
        modelBuilder.Entity<EvaluationSession>().Property(es => es.CutId).HasConversion(new StronglyTypedIdConverter<CutId>());
        modelBuilder.Entity<EvaluationSession>().Property(es => es.ProfessorId).HasConversion(new StronglyTypedIdConverter<ProfessorId>());
        modelBuilder.Entity<BaseQuestionAnswer>().Property(bqa => bqa.EvaluationSessionId).HasConversion(new StronglyTypedIdConverter<EvaluationSessionId>());
        modelBuilder.Entity<BaseQuestionAnswer>().Property(bqa => bqa.BaseQuestionId).HasConversion(new StronglyTypedIdConverter<BaseQuestionId>());
        modelBuilder.Entity<CustomQuestion>().Property(cq => cq.BaseQuestionAnswerId).HasConversion(new StronglyTypedIdConverter<BaseQuestionAnswerId>());
        modelBuilder.Entity<CustomQuestion>().Property(cq => cq.ProfessorId).HasConversion(new NullableStronglyTypedIdConverter<ProfessorId>());
        modelBuilder.Entity<CustomQuestionAnswer>().Property(cqa => cqa.EvaluationSessionId).HasConversion(new StronglyTypedIdConverter<EvaluationSessionId>());
        modelBuilder.Entity<CustomQuestionAnswer>().Property(cqa => cqa.CustomQuestionId).HasConversion(new StronglyTypedIdConverter<CustomQuestionId>());
        modelBuilder.Entity<AiUsageLog>().Property(aul => aul.EvaluationSessionId).HasConversion(new NullableStronglyTypedIdConverter<EvaluationSessionId>());
        modelBuilder.Entity<AiUsageLog>().Property(aul => aul.CustomQuestionId).HasConversion(new NullableStronglyTypedIdConverter<CustomQuestionId>());
        modelBuilder.Entity<ShiftSchedule>().Property(ss => ss.ShiftId).HasConversion(new StronglyTypedIdConverter<ShiftId>());
        modelBuilder.Entity<CutSummary>().Property(cs => cs.CutId).HasConversion(new StronglyTypedIdConverter<CutId>());
        modelBuilder.Entity<CutSummary>().Property(cs => cs.ProfessorId).HasConversion(new StronglyTypedIdConverter<ProfessorId>());
        modelBuilder.Entity<CutSummary>().Property(cs => cs.ModuleSubjectId).HasConversion(new StronglyTypedIdConverter<ModuleSubjectId>());
        modelBuilder.Entity<CutSummary>().Property(cs => cs.ModuleId).HasConversion(new StronglyTypedIdConverter<ModuleId>());
        modelBuilder.Entity<CutSummary>().Property(cs => cs.ProgramId).HasConversion(new StronglyTypedIdConverter<ProgramId>());
        modelBuilder.Entity<CutSummary>().Property(cs => cs.PeriodId).HasConversion(new StronglyTypedIdConverter<PeriodId>());
        modelBuilder.Entity<SubjectSummary>().Property(ss => ss.ModuleSubjectId).HasConversion(new StronglyTypedIdConverter<ModuleSubjectId>());
        modelBuilder.Entity<SubjectSummary>().Property(ss => ss.ProfessorId).HasConversion(new StronglyTypedIdConverter<ProfessorId>());
        modelBuilder.Entity<SubjectSummary>().Property(ss => ss.ModuleId).HasConversion(new StronglyTypedIdConverter<ModuleId>());
        modelBuilder.Entity<SubjectSummary>().Property(ss => ss.ProgramId).HasConversion(new StronglyTypedIdConverter<ProgramId>());
        modelBuilder.Entity<SubjectSummary>().Property(ss => ss.PeriodId).HasConversion(new StronglyTypedIdConverter<PeriodId>());
        modelBuilder.Entity<SubjectSummary>().Property(ss => ss.CutSummary1Id).HasConversion(new NullableStronglyTypedIdConverter<CutSummaryId>());
        modelBuilder.Entity<SubjectSummary>().Property(ss => ss.CutSummary2Id).HasConversion(new NullableStronglyTypedIdConverter<CutSummaryId>());
        modelBuilder.Entity<SubjectSummary>().Property(ss => ss.CutSummary3Id).HasConversion(new NullableStronglyTypedIdConverter<CutSummaryId>());
        
        // WhatsApp
        modelBuilder.Entity<WhatsAppMessage>().Property(m => m.Id).HasConversion(new StronglyTypedIdConverter<WhatsAppMessageId>());
        modelBuilder.Entity<WhatsAppConversation>().Property(c => c.Id).HasConversion(new StronglyTypedIdConverter<WhatsAppConversationId>());

        // Telegram
        modelBuilder.Entity<TelegramMessage>().Property(m => m.Id).HasConversion(new StronglyTypedIdConverter<TelegramMessageId>());
        modelBuilder.Entity<TelegramConversation>().Property(c => c.Id).HasConversion(new StronglyTypedIdConverter<TelegramConversationId>());
    }
}