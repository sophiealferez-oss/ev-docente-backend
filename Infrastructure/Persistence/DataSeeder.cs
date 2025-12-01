using Bogus;
using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.BaseQuestions;
using Domain.Entities.CustomQuestionAnswers;
using Domain.Entities.CustomQuestions;
using Domain.Entities.Cuts;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.Modules;
using Domain.Entities.Periods;
using Domain.Entities.Professors;
using Domain.Entities.ProfessorSubjects;
using Domain.Entities.Programs;
using Domain.Entities.ProgramTypes;
using Domain.Entities.Shifts;
using Domain.Entities.StudentEnrollments;
using Domain.Entities.Students;
using Domain.Entities.Subjects;
using Domain.ValueObjects;
using Domain.ValueObjects.Texts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public static class DataSeeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        var faker = new Faker("es");
        var seedReferenceDate = DateTime.UtcNow;

        // Shifts
        var shiftIds = new[] { new ShiftId(Guid.Parse("f8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e")), new ShiftId(Guid.Parse("f8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f")), new ShiftId(Guid.Parse("f8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e40")) };
        modelBuilder.Entity<Shift>().HasData(
            new { Id = shiftIds[0], Name = "Diurna", IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = shiftIds[1], Name = "Nocturna", IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = shiftIds[2], Name = "Fines de semana", IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }
        );

        // ProgramTypes
        var programTypeIds = new[] { new ProgramTypeId(Guid.Parse("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e")), new ProgramTypeId(Guid.Parse("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f")), new ProgramTypeId(Guid.Parse("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e40")) };
        modelBuilder.Entity<ProgramType>().HasData(
            new { Id = programTypeIds[0], Code = "TÉCNICOS LABORALES", IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programTypeIds[1], Code = "PREGRADOS", IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programTypeIds[2], Code = "POSTGRADOS", IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }
        );

        // Programs
        var programIds = Enumerable.Range(0, 28).Select(_ => new ProgramId(Guid.NewGuid())).ToArray();
        modelBuilder.Entity<Program>().HasData(
            // TÉCNICOS LABORALES (14)
            new { Id = programIds[0], Name = "Animación 2D y 3D", TotalPeriods = 2, ProgramTypeId = programTypeIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[1], Name = "Auxiliar Administrativo", TotalPeriods = 2, ProgramTypeId = programTypeIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[2], Name = "Auxiliar Contable y Financiero", TotalPeriods = 2, ProgramTypeId = programTypeIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[3], Name = "Auxiliar de Diseño Gráfico", TotalPeriods = 2, ProgramTypeId = programTypeIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[4], Name = "Auxiliar en Clínica Veterinaria", TotalPeriods = 2, ProgramTypeId = programTypeIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[5], Name = "Auxiliar en Enfermería", TotalPeriods = 2, ProgramTypeId = programTypeIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[6], Name = "Auxiliar en Talento Humano", TotalPeriods = 2, ProgramTypeId = programTypeIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[7], Name = "Cocina Nacional e Internacional", TotalPeriods = 2, ProgramTypeId = programTypeIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[8], Name = "Diseño, Confección y Mercadeo de Moda", TotalPeriods = 2, ProgramTypeId = programTypeIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[9], Name = "Inglés y Francés", TotalPeriods = 2, ProgramTypeId = programTypeIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[10], Name = "Investigadores Criminalísticos y Judiciales", TotalPeriods = 2, ProgramTypeId = programTypeIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[11], Name = "Operaciones de Software y Redes de Cómputo", TotalPeriods = 2, ProgramTypeId = programTypeIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[12], Name = "Productos Interactivos Digitales (Videojuegos)", TotalPeriods = 2, ProgramTypeId = programTypeIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[13], Name = "Seguridad Ocupacional", TotalPeriods = 2, ProgramTypeId = programTypeIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            // PREGRADOS (9)
            new { Id = programIds[14], Name = "Administración de Empresas", TotalPeriods = 10, ProgramTypeId = programTypeIds[1], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[15], Name = "Arquitectura", TotalPeriods = 10, ProgramTypeId = programTypeIds[1], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[16], Name = "Contaduría Pública", TotalPeriods = 10, ProgramTypeId = programTypeIds[1], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[17], Name = "Ingeniería de Sistemas", TotalPeriods = 10, ProgramTypeId = programTypeIds[1], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[18], Name = "Ingeniería de Software", TotalPeriods = 10, ProgramTypeId = programTypeIds[1], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[19], Name = "Ingeniería Industrial", TotalPeriods = 10, ProgramTypeId = programTypeIds[1], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[20], Name = "Psicología", TotalPeriods = 10, ProgramTypeId = programTypeIds[1], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[21], Name = "Derecho", TotalPeriods = 10, ProgramTypeId = programTypeIds[1], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[22], Name = "Medicina Veterinaria y Zootecnia", TotalPeriods = 10, ProgramTypeId = programTypeIds[1], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            // POSTGRADOS (5)
            new { Id = programIds[23], Name = "Derecho Administrativo y Contractual", TotalPeriods = 4, ProgramTypeId = programTypeIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[24], Name = "Derecho Penal y Criminalística", TotalPeriods = 4, ProgramTypeId = programTypeIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[25], Name = "Gerencia de Empresas", TotalPeriods = 4, ProgramTypeId = programTypeIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[26], Name = "Gerencia en Talento Humano", TotalPeriods = 4, ProgramTypeId = programTypeIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = programIds[27], Name = "Gerencia Financiera", TotalPeriods = 4, ProgramTypeId = programTypeIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }
        );

        // Periods
        var periodIds = Enumerable.Range(0, 28).Select(_ => new PeriodId(Guid.NewGuid())).ToArray();
        modelBuilder.Entity<Period>().HasData(
            new { Id = periodIds[0], PeriodNumber = 1, ProgramId = programIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = periodIds[1], PeriodNumber = 2, ProgramId = programIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }
        );

        // Modules
        var moduleIds = Enumerable.Range(0, 2).Select(_ => new ModuleId(Guid.NewGuid())).ToArray();
        modelBuilder.Entity<Domain.Entities.Modules.Module>().HasData(
            new { Id = moduleIds[0], ModuleNumber = 1, PeriodId = periodIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = moduleIds[1], ModuleNumber = 2, PeriodId = periodIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }
        );

        // Subjects
        var subjectIds = Enumerable.Range(0, 2).Select(_ => new SubjectId(Guid.NewGuid())).ToArray();
        modelBuilder.Entity<Subject>().HasData(
            new { Id = subjectIds[0], SubjectNumber = 1, Name = "Matemáticas", ModuleId = moduleIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = subjectIds[1], SubjectNumber = 2, Name = "Español", ModuleId = moduleIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }
        );

        // Cuts
        var cutIds = Enumerable.Range(0, 3).Select(_ => new CutId(Guid.NewGuid())).ToArray();
        modelBuilder.Entity<Cut>().HasData(
            new
            {
                Id = cutIds[0],
                CutNumber = 1,
                SubjectId = subjectIds[0],
                DurationInDays = 7,
                Status = CutStatuses.Active,
                ActiveFrom = seedReferenceDate,
                ActiveUntil = (DateTime?)null,
                ActivatedAt = seedReferenceDate,
                FinalizedAt = (DateTime?)null,
                IsDeleted = false,
                CreatedAt = seedReferenceDate,
                UpdatedAt = (DateTime?)null,
                DeletedAt = (DateTime?)null
            },
            new
            {
                Id = cutIds[1],
                CutNumber = 2,
                SubjectId = subjectIds[0],
                DurationInDays = 7,
                Status = CutStatuses.Pending,
                ActiveFrom = (DateTime?)null,
                ActiveUntil = (DateTime?)null,
                ActivatedAt = (DateTime?)null,
                FinalizedAt = (DateTime?)null,
                IsDeleted = false,
                CreatedAt = seedReferenceDate,
                UpdatedAt = (DateTime?)null,
                DeletedAt = (DateTime?)null
            },
            new
            {
                Id = cutIds[2],
                CutNumber = 3,
                SubjectId = subjectIds[0],
                DurationInDays = 7,
                Status = CutStatuses.Pending,
                ActiveFrom = (DateTime?)null,
                ActiveUntil = (DateTime?)null,
                ActivatedAt = (DateTime?)null,
                FinalizedAt = (DateTime?)null,
                IsDeleted = false,
                CreatedAt = seedReferenceDate,
                UpdatedAt = (DateTime?)null,
                DeletedAt = (DateTime?)null
            }
        );

        // Professors
        var professorIds = Enumerable.Range(0, 10).Select(_ => new ProfessorId(Guid.NewGuid())).ToArray();
        modelBuilder.Entity<Professor>().HasData(
            new { Id = professorIds[0], FullName = faker.Name.FullName(), Document = faker.Random.Number(10000000, 99999999).ToString(), ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[1], FullName = faker.Name.FullName(), Document = faker.Random.Number(10000000, 99999999).ToString(), ShiftId = shiftIds[1], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }
        );

        // ProfessorSubjects
        var professorSubjectIds = Enumerable.Range(0, 2).Select(_ => new ProfessorSubjectId(Guid.NewGuid())).ToArray();
        modelBuilder.Entity<ProfessorSubject>().HasData(
            new { Id = professorSubjectIds[0], ProfessorId = professorIds[0], SubjectId = subjectIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorSubjectIds[1], ProfessorId = professorIds[1], SubjectId = subjectIds[1], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }
        );

        // Students
        var studentIds = Enumerable.Range(0, 10).Select(_ => new StudentId(Guid.NewGuid())).ToArray();
        modelBuilder.Entity<Student>().HasData(
            new { Id = studentIds[0], Document = faker.Random.Number(100000000, 999999999).ToString(), PhoneNumber = faker.Phone.PhoneNumber(), FullName = faker.Name.FullName(), ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = studentIds[1], Document = faker.Random.Number(100000000, 999999999).ToString(), PhoneNumber = faker.Phone.PhoneNumber(), FullName = faker.Name.FullName(), ShiftId = shiftIds[1], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }
        );

        // StudentEnrollments
        var studentEnrollmentIds = Enumerable.Range(0, 2).Select(_ => new StudentEnrollmentId(Guid.NewGuid())).ToArray();
        modelBuilder.Entity<StudentEnrollment>().HasData(
            new { Id = studentEnrollmentIds[0], StudentId = studentIds[0], ProgramId = programIds[0], PeriodId = periodIds[0], ModuleId = moduleIds[0], SubjectId = subjectIds[0], EnrolledAt = seedReferenceDate, IsDeleted = false, DeletedAt = (DateTime?)null },
            new { Id = studentEnrollmentIds[1], StudentId = studentIds[1], ProgramId = programIds[0], PeriodId = periodIds[0], ModuleId = moduleIds[0], SubjectId = subjectIds[1], EnrolledAt = seedReferenceDate, IsDeleted = false, DeletedAt = (DateTime?)null }
        );

        // EvaluationSessions
        var evaluationSessionIds = Enumerable.Range(0, 2).Select(_ => new EvaluationSessionId(Guid.NewGuid())).ToArray();
        modelBuilder.Entity<EvaluationSession>().HasData(
            new { Id = evaluationSessionIds[0], StudentId = studentIds[0], ProgramId = programIds[0], PeriodId = periodIds[0], ModuleId = moduleIds[0], SubjectId = subjectIds[0], CutId = cutIds[0], ProfessorId = professorIds[0], ProfessorSubjectId = professorSubjectIds[0], StudentEnrollmentId = studentEnrollmentIds[0], RegisteredAt = seedReferenceDate, Status = EvaluationSessionStatus.Scheduled, Summary = EvaluationSummary.Create("").Value, IsDeleted = false, DeletedAt = (DateTime?)null },
            new { Id = evaluationSessionIds[1], StudentId = studentIds[1], ProgramId = programIds[0], PeriodId = periodIds[0], ModuleId = moduleIds[0], SubjectId = subjectIds[1], CutId = cutIds[0], ProfessorId = professorIds[1], ProfessorSubjectId = professorSubjectIds[1], StudentEnrollmentId = studentEnrollmentIds[1], RegisteredAt = seedReferenceDate, Status = EvaluationSessionStatus.Scheduled, Summary = EvaluationSummary.Create("").Value, IsDeleted = false, DeletedAt = (DateTime?)null }
        );

        // BaseQuestions
        var baseQuestionIds = new Guid[]
        {
            Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2895"), Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2896"), Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2897"),
            Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2898"), Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2899"), Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2900"),
            Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2901"), Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2902"), Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2903"),
            Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2904"), Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2905"), Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2906"),
            Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2907"), Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2908"), Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2909"),
            Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2910"), Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2911"), Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2912"),
            Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2913"), Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2914"), Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2915"),
            Guid.Parse("35fa6a23-bfa0-4923-bd58-d328cccb2916")
        };

        modelBuilder.Entity<BaseQuestion>().HasData(
            new { Id = new BaseQuestionId(baseQuestionIds[0]), Statement = BaseQuestionText.Create("¿Cómo percibe el inicio de la clase en este módulo?").Value, Order = 1, QuestionType = QuestionType.Rating, CutNumber = 1, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[1]), Statement = BaseQuestionText.Create("¿El profesor explicó claramente la estructura y dinámica de la asignatura?").Value, Order = 2, QuestionType = QuestionType.Rating, CutNumber = 1, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[2]), Statement = BaseQuestionText.Create("En las primeras sesiones, ¿los temas se comprendieron con facilidad?").Value, Order = 3, QuestionType = QuestionType.Rating, CutNumber = 1, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[3]), Statement = BaseQuestionText.Create("¿El ambiente en clase se ha sentido respetuoso y agradable?").Value, Order = 4, QuestionType = QuestionType.Rating, CutNumber = 1, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[4]), Statement = BaseQuestionText.Create("¿El profesor ha estado disponible y atento para resolver tus dudas?").Value, Order = 5, QuestionType = QuestionType.Rating, CutNumber = 1, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[5]), Statement = BaseQuestionText.Create("¿Se sientes motivado(a) a continuar participando activamente en esta clase?").Value, Order = 6, QuestionType = QuestionType.Rating, CutNumber = 1, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[6]), Statement = BaseQuestionText.Create("Menciona algo que el profesor hizo bien al inicio y que debería mantener:").Value, Order = 7, QuestionType = QuestionType.Text, CutNumber = 1, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[7]), Statement = BaseQuestionText.Create("A medida que avanza el módulo, ¿las explicaciones del profesor siguen siendo claras?").Value, Order = 1, QuestionType = QuestionType.Rating, CutNumber = 2, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[8]), Statement = BaseQuestionText.Create("¿Las actividades o ejemplos utilizados han ayudado a comprender mejor los temas?").Value, Order = 2, QuestionType = QuestionType.Rating, CutNumber = 2, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[9]), Statement = BaseQuestionText.Create("¿La retroalimentación que recibe del profesor ha servido para mejorar su desempeño?").Value, Order = 3, QuestionType = QuestionType.Rating, CutNumber = 2, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[10]), Statement = BaseQuestionText.Create("¿El ritmo de la clase ha sido adecuado (ni demasiado rápido ni demasiado lento)?").Value, Order = 4, QuestionType = QuestionType.Rating, CutNumber = 2, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[11]), Statement = BaseQuestionText.Create("Cuando surgen dificultades, ¿el profesor brinda acompañamiento oportuno?").Value, Order = 5, QuestionType = QuestionType.Rating, CutNumber = 2, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[12]), Statement = BaseQuestionText.Create("¿Siente que está avanzando en su aprendizaje dentro de la asignatura?").Value, Order = 6, QuestionType = QuestionType.Rating, CutNumber = 2, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[13]), Statement = BaseQuestionText.Create("Una acción o cambio que podría mejorar aún más la clase sería:").Value, Order = 7, QuestionType = QuestionType.Text, CutNumber = 2, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[14]), Statement = BaseQuestionText.Create("¿Considera que aprende contenidos y habilidades relevantes en esta asignatura?").Value, Order = 1, QuestionType = QuestionType.Rating, CutNumber = 3, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[15]), Statement = BaseQuestionText.Create("¿El profesor logró integrar los temas para dar coherencia al cierre del módulo?").Value, Order = 2, QuestionType = QuestionType.Rating, CutNumber = 3, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[16]), Statement = BaseQuestionText.Create("¿La forma de evaluación fue coherente con los temas trabajados (sin sorpresas)?").Value, Order = 3, QuestionType = QuestionType.Rating, CutNumber = 3, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[17]), Statement = BaseQuestionText.Create("¿Lo aprendido te resulta útil para su vida académica, profesional o personal?").Value, Order = 4, QuestionType = QuestionType.Rating, CutNumber = 3, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[18]), Statement = BaseQuestionText.Create("¿El trato del profesor fue respetuoso y positivo durante todo el módulo?").Value, Order = 5, QuestionType = QuestionType.Rating, CutNumber = 3, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[19]), Statement = BaseQuestionText.Create("En general, ¿cómo califica su experiencia con este profesor durante el módulo?").Value, Order = 6, QuestionType = QuestionType.Rating, CutNumber = 3, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[20]), Statement = BaseQuestionText.Create("¿Le gustaría volver a tener clases con este profesor en el futuro?").Value, Order = 7, QuestionType = QuestionType.Rating, CutNumber = 3, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new BaseQuestionId(baseQuestionIds[21]), Statement = BaseQuestionText.Create("Menciona algo que el profesor hizo muy bien y que debería mantener en sus clases:").Value, Order = 8, QuestionType = QuestionType.Text, CutNumber = 3, IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }
        );
    }
}

