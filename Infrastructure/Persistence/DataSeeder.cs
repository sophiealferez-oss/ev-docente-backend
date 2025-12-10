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

        // Periods - For Derecho program (programIds[21])
        var periodIds = new[] {
            new PeriodId(Guid.Parse("2b2c3d31-2b3c-2b2b-2b2c-2b3d2b2c1b1b")), // Period 1 for Derecho
            new PeriodId(Guid.Parse("2b2c3d31-2b3c-2b2b-2b2c-2b3d2b2c1b1c")), // Period 2 for Derecho
            new PeriodId(Guid.Parse("2b2c3d31-2b3c-2b2b-2b2c-2b3d2b2c1b1d"))  // Period 3 for Derecho
        };
        modelBuilder.Entity<Period>().HasData(
            new { Id = periodIds[0], PeriodNumber = 1, ProgramId = programIds[21], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = periodIds[1], PeriodNumber = 2, ProgramId = programIds[21], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = periodIds[2], PeriodNumber = 3, ProgramId = programIds[21], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }
        );

        // Modules - For Derecho program
        var moduleIds = new[] {
            new ModuleId(Guid.Parse("3c3d4e42-3c4d-3c3c-3c3d-3c4e3c3d2c2c")), // Module 1
            new ModuleId(Guid.Parse("3c3d4e42-3c4d-3c3c-3c3d-3c4e3c3d2c2d")), // Module 2
            new ModuleId(Guid.Parse("3c3d4e42-3c4d-3c3c-3c3d-3c4e3c3d2c2e"))  // Module 3
        };
        modelBuilder.Entity<Domain.Entities.Modules.Module>().HasData(
            new { Id = moduleIds[0], ModuleNumber = 1, PeriodId = periodIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = moduleIds[1], ModuleNumber = 2, PeriodId = periodIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = moduleIds[2], ModuleNumber = 3, PeriodId = periodIds[0], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }
        );

        // Subjects - Derecho subjects for Module 3 (36 total subjects as per the Excel data)
        var subjectIds = new[] {
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0a")), // DERECHO CIVIL GENERAL Y PERSONAS
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0b")), // TEORÍA DEL ESTADO Y LA CONSTITUCIÓN
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0c")), // DERECHO COMERCIAL GENERAL
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0d")), // DERECHO ADMINISTRATIVO GENERAL
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0e")), // DERECHO LABORAL INDIVIDUAL
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0f")), // ÉTICA JURÍDICA CÓDIGO DISCIPLINARIO DEL ABOGADO
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0g")), // HACIENDA PÚBLICA
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0h")), // METODOLOGÍA DE LA INVESTIGACIÓN
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0i")), // DERECHO TRIBUTARIO
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0j")), // DERECHO DE INFANCIA Y ADOLESCENCIA
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0k")), // CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO PENAL
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0l")), // CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO LABORAL
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0m")), // CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO LABORAL
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0n")), // CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO ADMINISTRATIVO
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0o")), // TEORÍA DEL ESTADO Y LA CONSTITUCIÓN
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0p")), // DERECHO CIVIL GENERAL Y PERSONAS
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0q")), // DERECHO ADMINISTRATIVO GENERAL
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0r")), // DERECHO COMERCIAL GENERAL
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0s")), // DERECHO COMERCIAL GENERAL
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0t")), // DERECHO ADMINISTRATIVO GENERAL
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0u")), // DERECHO LABORAL INDIVIDUAL
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0v")), // ÉTICA JURÍDICA CÓDIGO DISCIPLINARIO DEL ABOGADO
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0w")), // METODOLOGÍA DE LA INVESTIGACIÓN
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0x")), // HACIENDA PÚBLICA
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0y")), // HACIENDA PÚBLICA
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a0z")), // METODOLOGÍA DE LA INVESTIGACIÓN
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a1a")), // DERECHO DE INFANCIA Y ADOLESCENCIA
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a1b")), // DERECHO TRIBUTARIO
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a1c")), // DERECHO TRIBUTARIO
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a1d")), // DERECHO DE INFANCIA Y ADOLESCENCIA
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a1e")), // CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO PENAL
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a1f")), // CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO LABORAL
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a1g")), // CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO LABORAL
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a1h")), // CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO PENAL
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a1i")), // CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO PENAL
            new SubjectId(Guid.Parse("1a1b2c20-1a2b-1a1a-1a1b-1a2c1a1b0a1j"))  // CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO LABORAL
        };
        modelBuilder.Entity<Subject>().HasData(
            new { Id = subjectIds[0], SubjectNumber = 1, Name = "DERECHO CIVIL GENERAL Y PERSONAS", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[1], SubjectNumber = 2, Name = "TEORÍA DEL ESTADO Y LA CONSTITUCIÓN", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[2], SubjectNumber = 3, Name = "DERECHO COMERCIAL GENERAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[3], SubjectNumber = 4, Name = "DERECHO ADMINISTRATIVO GENERAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[4], SubjectNumber = 5, Name = "DERECHO LABORAL INDIVIDUAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[5], SubjectNumber = 6, Name = "ÉTICA JURÍDICA CÓDIGO DISCIPLINARIO DEL ABOGADO", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[6], SubjectNumber = 7, Name = "HACIENDA PÚBLICA", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[7], SubjectNumber = 8, Name = "METODOLOGÍA DE LA INVESTIGACIÓN", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[8], SubjectNumber = 9, Name = "DERECHO TRIBUTARIO", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[9], SubjectNumber = 10, Name = "DERECHO DE INFANCIA Y ADOLESCENCIA", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[10], SubjectNumber = 11, Name = "CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO PENAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[11], SubjectNumber = 12, Name = "CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO LABORAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[12], SubjectNumber = 13, Name = "CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO LABORAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[13], SubjectNumber = 14, Name = "CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO ADMINISTRATIVO", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[14], SubjectNumber = 15, Name = "TEORÍA DEL ESTADO Y LA CONSTITUCIÓN", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[15], SubjectNumber = 16, Name = "DERECHO CIVIL GENERAL Y PERSONAS", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[16], SubjectNumber = 17, Name = "DERECHO ADMINISTRATIVO GENERAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[17], SubjectNumber = 18, Name = "DERECHO COMERCIAL GENERAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[18], SubjectNumber = 19, Name = "DERECHO COMERCIAL GENERAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[19], SubjectNumber = 20, Name = "DERECHO ADMINISTRATIVO GENERAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[20], SubjectNumber = 21, Name = "DERECHO LABORAL INDIVIDUAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[21], SubjectNumber = 22, Name = "ÉTICA JURÍDICA CÓDIGO DISCIPLINARIO DEL ABOGADO", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[22], SubjectNumber = 23, Name = "METODOLOGÍA DE LA INVESTIGACIÓN", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[23], SubjectNumber = 24, Name = "HACIENDA PÚBLICA", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[24], SubjectNumber = 25, Name = "HACIENDA PÚBLICA", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[25], SubjectNumber = 26, Name = "METODOLOGÍA DE LA INVESTIGACIÓN", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[26], SubjectNumber = 27, Name = "DERECHO DE INFANCIA Y ADOLESCENCIA", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[27], SubjectNumber = 28, Name = "DERECHO TRIBUTARIO", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[28], SubjectNumber = 29, Name = "DERECHO TRIBUTARIO", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[29], SubjectNumber = 30, Name = "DERECHO DE INFANCIA Y ADOLESCENCIA", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[30], SubjectNumber = 31, Name = "CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO PENAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[31], SubjectNumber = 32, Name = "CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO LABORAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[32], SubjectNumber = 33, Name = "CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO LABORAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[33], SubjectNumber = 34, Name = "CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO PENAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[34], SubjectNumber = 35, Name = "CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO PENAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },  // Module 3
            new { Id = subjectIds[35], SubjectNumber = 36, Name = "CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO LABORAL", ModuleId = moduleIds[2], IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }  // Module 3
        );

        // Cuts - One for each subject (36 total)
        var cutIds = new Guid[]
        {
            Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d3d"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d3e"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d3f"),
            Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d4a"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d4b"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d4c"),
            Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d4d"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d4e"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d4f"),
            Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d5a"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d5b"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d5c"),
            Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d5d"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d5e"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d5f"),
            Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d6a"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d6b"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d6c"),
            Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d6d"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d6e"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d6f"),
            Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d7a"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d7b"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d7c"),
            Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d7d"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d7e"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d7f"),
            Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d8a"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d8b"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d8c"),
            Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d8d"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d8e"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d8f"),
            Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d9a"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d9b"), Guid.Parse("4d4e5f53-4e5f-4d4d-4d4e-4e5f4d4e3d9c")
        };

        modelBuilder.Entity<Cut>().HasData(
            // First 12 cuts for the first 12 subjects
            new { Id = new CutId(cutIds[0]), CutNumber = 1, SubjectId = subjectIds[0], DurationInDays = 7, Status = CutStatuses.Active, ActiveFrom = seedReferenceDate, ActiveUntil = (DateTime?)null, ActivatedAt = seedReferenceDate, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[1]), CutNumber = 1, SubjectId = subjectIds[1], DurationInDays = 7, Status = CutStatuses.Active, ActiveFrom = seedReferenceDate, ActiveUntil = (DateTime?)null, ActivatedAt = seedReferenceDate, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[2]), CutNumber = 1, SubjectId = subjectIds[2], DurationInDays = 7, Status = CutStatuses.Active, ActiveFrom = seedReferenceDate, ActiveUntil = (DateTime?)null, ActivatedAt = seedReferenceDate, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[3]), CutNumber = 1, SubjectId = subjectIds[3], DurationInDays = 7, Status = CutStatuses.Active, ActiveFrom = seedReferenceDate, ActiveUntil = (DateTime?)null, ActivatedAt = seedReferenceDate, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[4]), CutNumber = 1, SubjectId = subjectIds[4], DurationInDays = 7, Status = CutStatuses.Active, ActiveFrom = seedReferenceDate, ActiveUntil = (DateTime?)null, ActivatedAt = seedReferenceDate, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[5]), CutNumber = 1, SubjectId = subjectIds[5], DurationInDays = 7, Status = CutStatuses.Active, ActiveFrom = seedReferenceDate, ActiveUntil = (DateTime?)null, ActivatedAt = seedReferenceDate, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[6]), CutNumber = 1, SubjectId = subjectIds[6], DurationInDays = 7, Status = CutStatuses.Active, ActiveFrom = seedReferenceDate, ActiveUntil = (DateTime?)null, ActivatedAt = seedReferenceDate, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[7]), CutNumber = 1, SubjectId = subjectIds[7], DurationInDays = 7, Status = CutStatuses.Active, ActiveFrom = seedReferenceDate, ActiveUntil = (DateTime?)null, ActivatedAt = seedReferenceDate, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[8]), CutNumber = 1, SubjectId = subjectIds[8], DurationInDays = 7, Status = CutStatuses.Active, ActiveFrom = seedReferenceDate, ActiveUntil = (DateTime?)null, ActivatedAt = seedReferenceDate, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[9]), CutNumber = 1, SubjectId = subjectIds[9], DurationInDays = 7, Status = CutStatuses.Active, ActiveFrom = seedReferenceDate, ActiveUntil = (DateTime?)null, ActivatedAt = seedReferenceDate, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[10]), CutNumber = 1, SubjectId = subjectIds[10], DurationInDays = 7, Status = CutStatuses.Active, ActiveFrom = seedReferenceDate, ActiveUntil = (DateTime?)null, ActivatedAt = seedReferenceDate, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[11]), CutNumber = 1, SubjectId = subjectIds[11], DurationInDays = 7, Status = CutStatuses.Active, ActiveFrom = seedReferenceDate, ActiveUntil = (DateTime?)null, ActivatedAt = seedReferenceDate, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            // Next 12 cuts for the next 12 subjects
            new { Id = new CutId(cutIds[12]), CutNumber = 2, SubjectId = subjectIds[12], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[13]), CutNumber = 2, SubjectId = subjectIds[13], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[14]), CutNumber = 2, SubjectId = subjectIds[14], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[15]), CutNumber = 2, SubjectId = subjectIds[15], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[16]), CutNumber = 2, SubjectId = subjectIds[16], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[17]), CutNumber = 2, SubjectId = subjectIds[17], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[18]), CutNumber = 2, SubjectId = subjectIds[18], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[19]), CutNumber = 2, SubjectId = subjectIds[19], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[20]), CutNumber = 2, SubjectId = subjectIds[20], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[21]), CutNumber = 2, SubjectId = subjectIds[21], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[22]), CutNumber = 2, SubjectId = subjectIds[22], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[23]), CutNumber = 2, SubjectId = subjectIds[23], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            // Final 12 cuts for the last 12 subjects
            new { Id = new CutId(cutIds[24]), CutNumber = 3, SubjectId = subjectIds[24], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[25]), CutNumber = 3, SubjectId = subjectIds[25], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[26]), CutNumber = 3, SubjectId = subjectIds[26], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[27]), CutNumber = 3, SubjectId = subjectIds[27], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[28]), CutNumber = 3, SubjectId = subjectIds[28], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[29]), CutNumber = 3, SubjectId = subjectIds[29], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[30]), CutNumber = 3, SubjectId = subjectIds[30], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[31]), CutNumber = 3, SubjectId = subjectIds[31], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[32]), CutNumber = 3, SubjectId = subjectIds[32], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[33]), CutNumber = 3, SubjectId = subjectIds[33], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[34]), CutNumber = 3, SubjectId = subjectIds[34], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = new CutId(cutIds[35]), CutNumber = 3, SubjectId = subjectIds[35], DurationInDays = 7, Status = CutStatuses.Pending, ActiveFrom = (DateTime?)null, ActiveUntil = (DateTime?)null, ActivatedAt = (DateTime?)null, FinalizedAt = (DateTime?)null, IsDeleted = false, CreatedAt = seedReferenceDate, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }
        );

        // Professors - Data from Profesores_Derecho(3).xlsx
        var professorIds = new[] {
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b1a")), // ANGELICA MARÍA MOLINA MENESES
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b1b")), // ALEXANDER JAIMES MEDINA
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b1c")), // GERMAN PARRADO
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b1d")), // VILMA PILAR RICO GARZÓN
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b1e")), // CARLOS BALLEN
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b1f")), // CAMILA SEGURA MONTENEGRO
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b2a")), // JOSÉ IGNACIO ARCIA
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b2b")), // JULIANA URIBE DELGADO
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b2c")), // JOSÉ FARID POLANIA
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b2d")), // EDUARDO GÓMEZ GRANADOS
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b2e")), // GAMELIEL GULFO FERNÁNDEZ
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b2f")), // EDWIN ALBERTO SÁNCHEZ
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b3a")), // MAURICIO ARIAS CORREAL
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b3b")), // JOSÉ GONZÁLEZ
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b3c")), // FRANCISCO PERDOMO
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b3d")), // ANGELA MENDOZA VELANDIA
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b3e")), // CARLOS ALBERTO CASTRO RENDÓN
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b3f")), // DAVID FELIPE KLEEFELD CUARTAS
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b4a")), // DIANA PATRICIA SANTOS HERRERA
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b4b")), // JORGE GÓMEZ FONSECA
            new ProfessorId(Guid.Parse("8c8e4d41-7e5b-4a2a-9d3e-8e4f3a3c2b4c"))  // DERLY CATHERINE MUNERA
        };
        modelBuilder.Entity<Professor>().HasData(
            new { Id = professorIds[0], FullName = "ANGELICA MARÍA MOLINA MENESES", Document = "12345678", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[1], FullName = "ALEXANDER JAIMES MEDINA", Document = "23456789", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[2], FullName = "GERMAN PARRADO", Document = "34567890", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[3], FullName = "VILMA PILAR RICO GARZÓN", Document = "45678901", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[4], FullName = "CARLOS BALLEN", Document = "56789012", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[5], FullName = "CAMILA SEGURA MONTENEGRO", Document = "67890123", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[6], FullName = "JOSÉ IGNACIO ARCIA", Document = "78901234", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[7], FullName = "JULIANA URIBE DELGADO", Document = "89012345", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[8], FullName = "JOSÉ FARID POLANIA", Document = "90123456", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[9], FullName = "EDUARDO GÓMEZ GRANADOS", Document = "11223344", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[10], FullName = "GAMELIEL GULFO FERNÁNDEZ", Document = "22334455", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[11], FullName = "EDWIN ALBERTO SÁNCHEZ", Document = "33445566", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[12], FullName = "MAURICIO ARIAS CORREAL", Document = "44556677", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[13], FullName = "JOSÉ GONZÁLEZ", Document = "55667788", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[14], FullName = "FRANCISCO PERDOMO", Document = "66778899", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[15], FullName = "ANGELA MENDOZA VELANDIA", Document = "77889900", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[16], FullName = "CARLOS ALBERTO CASTRO RENDÓN", Document = "88990011", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[17], FullName = "DAVID FELIPE KLEEFELD CUARTAS", Document = "99001122", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[18], FullName = "DIANA PATRICIA SANTOS HERRERA", Document = "10101010", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[19], FullName = "JORGE GÓMEZ FONSECA", Document = "20202020", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = professorIds[20], FullName = "DERLY CATHERINE MUNERA", Document = "30303030", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }
        );

        // ProfessorSubjects - Real associations from Excel for Module 3
        var professorSubjectIds = new[] {
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c2a")), // ANGELICA MARÍA MOLINA MENESES -> DERECHO CIVIL GENERAL Y PERSONAS
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c2b")), // ALEXANDER JAIMES MEDINA -> TEORÍA DEL ESTADO Y LA CONSTITUCIÓN
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c2c")), // GERMAN PARRADO -> DERECHO COMERCIAL GENERAL
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c2d")), // VILMA PILAR RICO GARZÓN -> DERECHO ADMINISTRATIVO GENERAL
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c2e")), // CARLOS BALLEN -> DERECHO LABORAL INDIVIDUAL
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c2f")), // CAMILA SEGURA MONTENEGRO -> CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO LABORAL
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c3a")), // JOSÉ IGNACIO ARCIA -> CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO PENAL
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c3b")), // JULIANA URIBE DELGADO -> DERECHO DE INFANCIA Y ADOLESCENCIA
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c3c")), // JOSÉ FARID POLANIA -> CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO PENAL
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c3d")), // EDUARDO GÓMEZ GRANADOS -> DERECHO TRIBUTARIO
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c3e")), // GAMELIEL GULFO FERNÁNDEZ -> CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO LABORAL
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c3f")), // EDWIN ALBERTO SÁNCHEZ -> DERECHO CIVIL GENERAL Y PERSONAS
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c4a")), // MAURICIO ARIAS CORREAL -> DERECHO ADMINISTRATIVO GENERAL
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c4b")), // JOSÉ GONZÁLEZ -> DERECHO COMERCIAL GENERAL
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c4c")), // FRANCISCO PERDOMO -> HACIENDA PÚBLICA
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c4d")), // ANGELA MENDOZA VELANDIA -> ÉTICA JURÍDICA CÓDIGO DISCIPLINARIO DEL ABOGADO
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c4e")), // CARLOS ALBERTO CASTRO RENDÓN -> DERECHO TRIBUTARIO
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c4f")), // DAVID FELIPE KLEEFELD CUARTAS -> METODOLOGÍA DE LA INVESTIGACIÓN
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c5a")), // DIANA PATRICIA SANTOS HERRERA -> DERECHO DE INFANCIA Y ADOLESCENCIA
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c5b")), // JORGE GÓMEZ FONSECA -> TEORÍA DEL ESTADO Y LA CONSTITUCIÓN
            new ProfessorSubjectId(Guid.Parse("9d9f5e52-8f6c-5b3b-0e4f-9f5g4b4d3c5c"))  // DERLY CATHERINE MUNERA -> CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO LABORAL
        };
        modelBuilder.Entity<ProfessorSubject>().HasData(
            new { Id = professorSubjectIds[0], ProfessorId = professorIds[0], SubjectId = subjectIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // ANGELICA MARÍA MOLINA MENESES -> DERECHO CIVIL GENERAL Y PERSONAS
            new { Id = professorSubjectIds[1], ProfessorId = professorIds[1], SubjectId = subjectIds[1], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // ALEXANDER JAIMES MEDINA -> TEORÍA DEL ESTADO Y LA CONSTITUCIÓN
            new { Id = professorSubjectIds[2], ProfessorId = professorIds[2], SubjectId = subjectIds[2], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // GERMAN PARRADO -> DERECHO COMERCIAL GENERAL
            new { Id = professorSubjectIds[3], ProfessorId = professorIds[3], SubjectId = subjectIds[3], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // VILMA PILAR RICO GARZÓN -> DERECHO ADMINISTRATIVO GENERAL
            new { Id = professorSubjectIds[4], ProfessorId = professorIds[4], SubjectId = subjectIds[4], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // CARLOS BALLEN -> DERECHO LABORAL INDIVIDUAL
            new { Id = professorSubjectIds[5], ProfessorId = professorIds[5], SubjectId = subjectIds[11], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // CAMILA SEGURA MONTENEGRO -> CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO LABORAL
            new { Id = professorSubjectIds[6], ProfessorId = professorIds[6], SubjectId = subjectIds[10], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // JOSÉ IGNACIO ARCIA -> CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO PENAL
            new { Id = professorSubjectIds[7], ProfessorId = professorIds[7], SubjectId = subjectIds[9], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // JULIANA URIBE DELGADO -> DERECHO DE INFANCIA Y ADOLESCENCIA
            new { Id = professorSubjectIds[8], ProfessorId = professorIds[8], SubjectId = subjectIds[10], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // JOSÉ FARID POLANIA -> CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO PENAL
            new { Id = professorSubjectIds[9], ProfessorId = professorIds[9], SubjectId = subjectIds[8], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // EDUARDO GÓMEZ GRANADOS -> DERECHO TRIBUTARIO
            new { Id = professorSubjectIds[10], ProfessorId = professorIds[10], SubjectId = subjectIds[11], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // GAMELIEL GULFO FERNÁNDEZ -> CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO LABORAL
            new { Id = professorSubjectIds[11], ProfessorId = professorIds[11], SubjectId = subjectIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // EDWIN ALBERTO SÁNCHEZ -> DERECHO CIVIL GENERAL Y PERSONAS
            new { Id = professorSubjectIds[12], ProfessorId = professorIds[12], SubjectId = subjectIds[3], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // MAURICIO ARIAS CORREAL -> DERECHO ADMINISTRATIVO GENERAL
            new { Id = professorSubjectIds[13], ProfessorId = professorIds[13], SubjectId = subjectIds[2], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // JOSÉ GONZÁLEZ -> DERECHO COMERCIAL GENERAL
            new { Id = professorSubjectIds[14], ProfessorId = professorIds[14], SubjectId = subjectIds[6], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // FRANCISCO PERDOMO -> HACIENDA PÚBLICA
            new { Id = professorSubjectIds[15], ProfessorId = professorIds[15], SubjectId = subjectIds[5], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // ANGELA MENDOZA VELANDIA -> ÉTICA JURÍDICA CÓDIGO DISCIPLINARIO DEL ABOGADO
            new { Id = professorSubjectIds[16], ProfessorId = professorIds[16], SubjectId = subjectIds[8], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // CARLOS ALBERTO CASTRO RENDÓN -> DERECHO TRIBUTARIO
            new { Id = professorSubjectIds[17], ProfessorId = professorIds[17], SubjectId = subjectIds[7], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // DAVID FELIPE KLEEFELD CUARTAS -> METODOLOGÍA DE LA INVESTIGACIÓN
            new { Id = professorSubjectIds[18], ProfessorId = professorIds[18], SubjectId = subjectIds[9], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // DIANA PATRICIA SANTOS HERRERA -> DERECHO DE INFANCIA Y ADOLESCENCIA
            new { Id = professorSubjectIds[19], ProfessorId = professorIds[19], SubjectId = subjectIds[1], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }, // JORGE GÓMEZ FONSECA -> TEORÍA DEL ESTADO Y LA CONSTITUCIÓN
            new { Id = professorSubjectIds[20], ProfessorId = professorIds[20], SubjectId = subjectIds[11], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }  // DERLY CATHERINE MUNERA -> CONSULTORIO JURÍDICO TEÓRICO PRÁCTICO LABORAL
        );

        // Students - Data from Diurno_Derecho(1).xlsx
        var studentIds = new[] {
            new StudentId(Guid.Parse("7b7d3c30-6d4a-3a1a-8c2e-7d3e2a2b1a0a")),
            new StudentId(Guid.Parse("7b7d3c30-6d4a-3a1a-8c2e-7d3e2a2b1a0b")),
            new StudentId(Guid.Parse("7b7d3c30-6d4a-3a1a-8c2e-7d3e2a2b1a0c")),
            new StudentId(Guid.Parse("7b7d3c30-6d4a-3a1a-8c2e-7d3e2a2b1a0d")) };
        modelBuilder.Entity<Student>().HasData(
            new { Id = studentIds[0], Document = "112233445", PhoneNumber = "3001234567", FullName = "Juan Sebastián Martínez Torres", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = studentIds[1], Document = "998877665", PhoneNumber = "3109876543", FullName = "María Camila Gómez Restrepo", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = studentIds[2], Document = "102938475", PhoneNumber = "3118765432", FullName = "Andrés Felipe Rodríguez Sánchez", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null },
            new { Id = studentIds[3], Document = "807968574", PhoneNumber = "3201234567", FullName = "Sofía Valentina Jiménez López", ShiftId = shiftIds[0], IsDeleted = false, CreatedAt = DateTime.UtcNow, UpdatedAt = (DateTime?)null, DeletedAt = (DateTime?)null }
        );

        // StudentEnrollments - Enrolling students in Derecho program Module 3
        var studentEnrollmentIds = new[] {
            new StudentEnrollmentId(Guid.Parse("6a6c2b2f-5c39-2a0a-7b1d-6c2d1a1c0a9a")),
            new StudentEnrollmentId(Guid.Parse("6a6c2b2f-5c39-2a0a-7b1d-6c2d1a1c0a9b")),
            new StudentEnrollmentId(Guid.Parse("6a6c2b2f-5c39-2a0a-7b1d-6c2d1a1c0a9c")),
            new StudentEnrollmentId(Guid.Parse("6a6c2b2f-5c39-2a0a-7b1d-6c2d1a1c0a9d")) };
        modelBuilder.Entity<StudentEnrollment>().HasData(
            new { Id = studentEnrollmentIds[0], StudentId = studentIds[0], ProgramId = programIds[21], PeriodId = periodIds[0], ModuleId = moduleIds[2], SubjectId = subjectIds[0], EnrolledAt = seedReferenceDate, IsDeleted = false, DeletedAt = (DateTime?)null }, // Module 3
            new { Id = studentEnrollmentIds[1], StudentId = studentIds[1], ProgramId = programIds[21], PeriodId = periodIds[0], ModuleId = moduleIds[2], SubjectId = subjectIds[1], EnrolledAt = seedReferenceDate, IsDeleted = false, DeletedAt = (DateTime?)null }, // Module 3
            new { Id = studentEnrollmentIds[2], StudentId = studentIds[2], ProgramId = programIds[21], PeriodId = periodIds[0], ModuleId = moduleIds[2], SubjectId = subjectIds[2], EnrolledAt = seedReferenceDate, IsDeleted = false, DeletedAt = (DateTime?)null }, // Module 3
            new { Id = studentEnrollmentIds[3], StudentId = studentIds[3], ProgramId = programIds[21], PeriodId = periodIds[0], ModuleId = moduleIds[2], SubjectId = subjectIds[3], EnrolledAt = seedReferenceDate, IsDeleted = false, DeletedAt = (DateTime?)null } // Module 3
        );

        // EvaluationSessions for Module 3
        var evaluationSessionIds = new[] {
            new EvaluationSessionId(Guid.Parse("5a5b1a1e-4b28-1a9a-6a0c-5b1c0a0b9a8a")),
            new EvaluationSessionId(Guid.Parse("5a5b1a1e-4b28-1a9a-6a0c-5b1c0a0b9a8b")),
            new EvaluationSessionId(Guid.Parse("5a5b1a1e-4b28-1a9a-6a0c-5b1c0a0b9a8c")),
            new EvaluationSessionId(Guid.Parse("5a5b1a1e-4b28-1a9a-6a0c-5b1c0a0b9a8d")) };
        modelBuilder.Entity<EvaluationSession>().HasData(
            new { Id = evaluationSessionIds[0], StudentId = studentIds[0], ProgramId = programIds[21], PeriodId = periodIds[0], ModuleId = moduleIds[2], SubjectId = subjectIds[0], CutId = cutIds[0], ProfessorId = professorIds[0], ProfessorSubjectId = professorSubjectIds[0], StudentEnrollmentId = studentEnrollmentIds[0], RegisteredAt = seedReferenceDate, Status = EvaluationSessionStatus.Scheduled, Summary = EvaluationSummary.Create("").Value, IsDeleted = false, DeletedAt = (DateTime?)null },
            new { Id = evaluationSessionIds[1], StudentId = studentIds[1], ProgramId = programIds[21], PeriodId = periodIds[0], ModuleId = moduleIds[2], SubjectId = subjectIds[1], CutId = cutIds[1], ProfessorId = professorIds[1], ProfessorSubjectId = professorSubjectIds[1], StudentEnrollmentId = studentEnrollmentIds[1], RegisteredAt = seedReferenceDate, Status = EvaluationSessionStatus.Scheduled, Summary = EvaluationSummary.Create("").Value, IsDeleted = false, DeletedAt = (DateTime?)null },
            new { Id = evaluationSessionIds[2], StudentId = studentIds[2], ProgramId = programIds[21], PeriodId = periodIds[0], ModuleId = moduleIds[2], SubjectId = subjectIds[2], CutId = cutIds[2], ProfessorId = professorIds[2], ProfessorSubjectId = professorSubjectIds[2], StudentEnrollmentId = studentEnrollmentIds[2], RegisteredAt = seedReferenceDate, Status = EvaluationSessionStatus.Scheduled, Summary = EvaluationSummary.Create("").Value, IsDeleted = false, DeletedAt = (DateTime?)null },
            new { Id = evaluationSessionIds[3], StudentId = studentIds[3], ProgramId = programIds[21], PeriodId = periodIds[0], ModuleId = moduleIds[2], SubjectId = subjectIds[3], CutId = cutIds[3], ProfessorId = professorIds[3], ProfessorSubjectId = professorSubjectIds[3], StudentEnrollmentId = studentEnrollmentIds[3], RegisteredAt = seedReferenceDate, Status = EvaluationSessionStatus.Scheduled, Summary = EvaluationSummary.Create("").Value, IsDeleted = false, DeletedAt = (DateTime?)null }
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

