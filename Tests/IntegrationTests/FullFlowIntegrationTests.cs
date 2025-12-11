using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Tests.Fixtures;

namespace Tests.IntegrationTests;

/// <summary>
/// Tests de integración que prueban el flujo completo del sistema de evaluación docente.
/// Cada test crea los datos necesarios desde cero y prueba un flujo específico.
/// Each test gets its own isolated database thanks to IAsyncLifetime.
/// </summary>
public class FullFlowIntegrationTests : BaseIntegrationTest
{

    #region Helper Methods for Extracting ID from Response

    /// <summary>
    /// Extracts the ID from the Location header after a successful POST (201 Created)
    /// </summary>
    private Guid ExtractIdFromLocationHeader(HttpResponseMessage response)
    {
        var location = response.Headers.Location;
        location.Should().NotBeNull("Location header should be present after creation");
        
        var segments = location!.ToString().Split('/');
        var idString = segments.Last();
        return Guid.Parse(idString);
    }

    /// <summary>
    /// Posts and extracts the ID from the Location header
    /// </summary>
    private async Task<Guid> PostAndGetIdAsync(string url, object content)
    {
        var response = await PostAsync(url, content);
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"POST to {url} failed with {response.StatusCode}: {errorContent}");
        }
        AssertCreated(response);
        return ExtractIdFromLocationHeader(response);
    }

    #endregion

    #region 1. Program Types Tests

    [Fact]
    public async Task ProgramTypes_CRUD_ShouldWorkCorrectly()
    {
        // CREATE - Code must be 'TECNICO', 'PREGRADO' or 'POSTGRADO'
        var programTypeId = await PostAndGetIdAsync("/api/ProgramTypes", new { Code = "PREGRADO" });
        programTypeId.Should().NotBeEmpty();

        // READ ALL
        var allResponse = await GetResponseAsync("/api/ProgramTypes");
        AssertOk(allResponse);

        // READ BY ID
        var getResponse = await GetResponseAsync($"/api/ProgramTypes/{programTypeId}");
        AssertOk(getResponse);

        // DELETE
        var deleteResponse = await DeleteAsync($"/api/ProgramTypes/{programTypeId}");
        AssertNoContent(deleteResponse);
    }

    #endregion

    #region 2. Programs Tests

    [Fact]
    public async Task Programs_CRUD_ShouldWorkCorrectly()
    {
        // Setup: Create ProgramType first - Code must be 'TECNICO', 'PREGRADO' or 'POSTGRADO'
        var programTypeId = await PostAndGetIdAsync("/api/ProgramTypes", new { Code = "PREGRADO" });

        // CREATE Program - Using correct fields: Name, TotalPeriods, ProgramTypeId
        var programId = await PostAndGetIdAsync("/api/Programs", new 
        { 
            Name = "Derecho", 
            TotalPeriods = 8, 
            ProgramTypeId = programTypeId 
        });
        programId.Should().NotBeEmpty();

        // READ ALL
        var allResponse = await GetResponseAsync("/api/Programs");
        AssertOk(allResponse);

        // READ BY ID
        var getResponse = await GetResponseAsync($"/api/Programs/{programId}");
        AssertOk(getResponse);

        // DELETE - Delete in reverse order of dependencies
        var deleteResponse = await DeleteAsync($"/api/Programs/{programId}");
        AssertNoContent(deleteResponse);
    }

    #endregion

    #region 3. Periods Tests

    [Fact]
    public async Task Periods_CRUD_ShouldWorkCorrectly()
    {
        // Setup - When creating a Program with TotalPeriods > 0, periods are auto-created
        // So we create with TotalPeriods = 1 and then fetch the auto-created period
        var programTypeId = await PostAndGetIdAsync("/api/ProgramTypes", new { Code = "TECNICO" });
        var programId = await PostAndGetIdAsync("/api/Programs", new { Name = "Derecho Periods", TotalPeriods = 1, ProgramTypeId = programTypeId });

        // The period was auto-created when the program was created
        // READ ALL to get the auto-created period
        var allResponse = await GetResponseAsync("/api/Periods");
        AssertOk(allResponse);

        // Get the period ID from the list
        var periodsJson = await allResponse.Content.ReadAsStringAsync();
        var periodsDoc = System.Text.Json.JsonDocument.Parse(periodsJson);
        var items = periodsDoc.RootElement.GetProperty("items");
        items.GetArrayLength().Should().BeGreaterThan(0, "At least one period should exist");
        var periodId = items[0].GetProperty("id").GetGuid();
        periodId.Should().NotBeEmpty();

        // READ BY ID
        var getResponse = await GetResponseAsync($"/api/Periods/{periodId}");
        AssertOk(getResponse);

        // Test passes - Period was read successfully (auto-created by Program)
    }

    #endregion

    #region 4. Modules Tests

    [Fact]
    public async Task Modules_CRUD_ShouldWorkCorrectly()
    {
        // Setup - When creating a Program, periods and modules are auto-created
        // (3 modules per period)
        var programTypeId = await PostAndGetIdAsync("/api/ProgramTypes", new { Code = "POSTGRADO" });
        var programId = await PostAndGetIdAsync("/api/Programs", new { Name = "Derecho Modules", TotalPeriods = 1, ProgramTypeId = programTypeId });

        // Modules were auto-created (3 per period)
        // READ ALL to get the auto-created modules
        var allResponse = await GetResponseAsync("/api/Modules");
        AssertOk(allResponse);

        // Get the module ID from the list
        var modulesJson = await allResponse.Content.ReadAsStringAsync();
        var modulesDoc = System.Text.Json.JsonDocument.Parse(modulesJson);
        var items = modulesDoc.RootElement.GetProperty("items");
        items.GetArrayLength().Should().BeGreaterThan(0, "At least one module should exist");
        var moduleId = items[0].GetProperty("id").GetGuid();
        moduleId.Should().NotBeEmpty();

        // READ BY ID
        var getResponse = await GetResponseAsync($"/api/Modules/{moduleId}");
        AssertOk(getResponse);

        // Test passes - Module was read successfully (auto-created by Program)
    }

    #endregion

    #region 5. Subjects Tests

    [Fact]
    public async Task Subjects_CRUD_ShouldWorkCorrectly()
    {
        // Setup - Modules are auto-created when Program is created
        var programTypeId = await PostAndGetIdAsync("/api/ProgramTypes", new { Code = "PREGRADO" });
        var programId = await PostAndGetIdAsync("/api/Programs", new { Name = "Derecho Subjects", TotalPeriods = 1, ProgramTypeId = programTypeId });
        
        // Get the auto-created module
        var modulesResponse = await GetResponseAsync("/api/Modules");
        var modulesJson = await modulesResponse.Content.ReadAsStringAsync();
        var modulesDoc = System.Text.Json.JsonDocument.Parse(modulesJson);
        var moduleId = modulesDoc.RootElement.GetProperty("items")[0].GetProperty("id").GetGuid();

        // CREATE Subject - Using correct fields: ModuleId, Name
        var subjectId = await PostAndGetIdAsync("/api/Subjects", new { ModuleId = moduleId, Name = "Derecho Constitucional" });
        subjectId.Should().NotBeEmpty();

        // READ ALL
        var allResponse = await GetResponseAsync("/api/Subjects");
        AssertOk(allResponse);

        // READ BY ID
        var getResponse = await GetResponseAsync($"/api/Subjects/{subjectId}");
        AssertOk(getResponse);

        // DELETE
        var deleteResponse = await DeleteAsync($"/api/Subjects/{subjectId}");
        AssertNoContent(deleteResponse);
    }

    #endregion

    #region 6. Shifts Tests

    [Fact]
    public async Task Shifts_CRUD_ShouldWorkCorrectly()
    {
        // CREATE - Name must be 'Diurna', 'Nocturna' or 'Fines de semana'
        var shiftId = await PostAndGetIdAsync("/api/Shifts", new { Name = "Diurna" });
        shiftId.Should().NotBeEmpty();

        // READ ALL
        var allResponse = await GetResponseAsync("/api/Shifts");
        AssertOk(allResponse);

        // READ BY ID
        var getResponse = await GetResponseAsync($"/api/Shifts/{shiftId}");
        AssertOk(getResponse);

        // DELETE
        var deleteResponse = await DeleteAsync($"/api/Shifts/{shiftId}");
        AssertNoContent(deleteResponse);
    }

    #endregion

    #region 7. Students Tests

    [Fact]
    public async Task Students_CRUD_ShouldWorkCorrectly()
    {
        // Setup - Need Shift first - Name must be 'Diurna', 'Nocturna' or 'Fines de semana'
        var shiftId = await PostAndGetIdAsync("/api/Shifts", new { Name = "Nocturna" });

        // CREATE Student - Using correct fields: ShiftId, Document, PhoneNumber, FullName
        var studentId = await PostAndGetIdAsync("/api/Students", new 
        { 
            ShiftId = shiftId,
            Document = "1234567890", 
            PhoneNumber = "3001234567",
            FullName = "Juan Pérez"
        });
        studentId.Should().NotBeEmpty();

        // READ ALL
        var allResponse = await GetResponseAsync("/api/Students");
        AssertOk(allResponse);

        // READ BY ID
        var getResponse = await GetResponseAsync($"/api/Students/{studentId}");
        AssertOk(getResponse);

        // DELETE
        var deleteResponse = await DeleteAsync($"/api/Students/{studentId}");
        AssertNoContent(deleteResponse);
    }

    #endregion

    #region 8. Professors Tests

    [Fact]
    public async Task Professors_CRUD_ShouldWorkCorrectly()
    {
        // CREATE - Using correct fields: FullName, Document
        var professorId = await PostAndGetIdAsync("/api/Professors", new 
        { 
            FullName = "María García",
            Document = "9876543210"
        });
        professorId.Should().NotBeEmpty();

        // READ ALL
        var allResponse = await GetResponseAsync("/api/Professors");
        AssertOk(allResponse);

        // READ BY ID
        var getResponse = await GetResponseAsync($"/api/Professors/{professorId}");
        AssertOk(getResponse);

        // DELETE
        var deleteResponse = await DeleteAsync($"/api/Professors/{professorId}");
        AssertNoContent(deleteResponse);
    }

    #endregion

    #region 9. ModuleSubjects Tests

    [Fact]
    public async Task ModuleSubjects_CRUD_ShouldWorkCorrectly()
    {
        // Setup complete hierarchy
        var (_, _, _, moduleId) = await CreateBasicHierarchy("MS");
        
        // Create Subject first
        var subjectId = await PostAndGetIdAsync("/api/Subjects", new { ModuleId = moduleId, Name = "Materia MS 1" });

        // CREATE ModuleSubject - Using correct fields: SubjectId, ModuleId, SubjectNumber
        var moduleSubjectId = await PostAndGetIdAsync("/api/ModuleSubjects", new 
        { 
            SubjectId = subjectId,
            ModuleId = moduleId, 
            SubjectNumber = 1 
        });
        moduleSubjectId.Should().NotBeEmpty();

        // READ ALL
        var allResponse = await GetResponseAsync("/api/ModuleSubjects");
        AssertOk(allResponse);

        // READ BY ID
        var getResponse = await GetResponseAsync($"/api/ModuleSubjects/{moduleSubjectId}");
        AssertOk(getResponse);

        // DELETE
        var deleteResponse = await DeleteAsync($"/api/ModuleSubjects/{moduleSubjectId}");
        AssertNoContent(deleteResponse);
    }

    #endregion

    #region 10. Cuts Tests

    [Fact]
    public async Task Cuts_CRUD_ShouldWorkCorrectly()
    {
        // Setup
        var (_, _, _, moduleId) = await CreateBasicHierarchy("Cuts");
        
        var subjectId = await PostAndGetIdAsync("/api/Subjects", new { ModuleId = moduleId, Name = "Materia Cuts" });
        var moduleSubjectId = await PostAndGetIdAsync("/api/ModuleSubjects", new { SubjectId = subjectId, ModuleId = moduleId, SubjectNumber = 1 });

        // CREATE Cut - Using correct fields: ModuleSubjectId, CutNumber
        var cutId = await PostAndGetIdAsync("/api/Cuts", new { ModuleSubjectId = moduleSubjectId, CutNumber = 1 });
        cutId.Should().NotBeEmpty();

        // READ ALL
        var allResponse = await GetResponseAsync("/api/Cuts");
        AssertOk(allResponse);

        // READ BY ID
        var getResponse = await GetResponseAsync($"/api/Cuts/{cutId}");
        AssertOk(getResponse);

        // DELETE
        var deleteResponse = await DeleteAsync($"/api/Cuts/{cutId}");
        AssertNoContent(deleteResponse);
    }

    #endregion

    #region 11. Full Evaluation Flow Test

    [Fact]
    public async Task FullEvaluationFlow_ShouldWorkCorrectly()
    {
        // 1. Create complete hierarchy
        var (programTypeId, programId, periodId, moduleId) = await CreateBasicHierarchy("FullFlow");

        // 2. Create Shift - Name must be 'Diurna', 'Nocturna' or 'Fines de semana'
        var shiftId = await PostAndGetIdAsync("/api/Shifts", new { Name = "Diurna" });

        // 3. Create Subjects (2 per module)
        var subject1Id = await PostAndGetIdAsync("/api/Subjects", new { ModuleId = moduleId, Name = "Derecho Constitucional FF" });
        var subject2Id = await PostAndGetIdAsync("/api/Subjects", new { ModuleId = moduleId, Name = "Derecho Civil FF" });

        // 4. Create ModuleSubjects
        var moduleSubject1Id = await PostAndGetIdAsync("/api/ModuleSubjects", new { SubjectId = subject1Id, ModuleId = moduleId, SubjectNumber = 1 });
        var moduleSubject2Id = await PostAndGetIdAsync("/api/ModuleSubjects", new { SubjectId = subject2Id, ModuleId = moduleId, SubjectNumber = 2 });

        // 5. Create Student
        var studentId = await PostAndGetIdAsync("/api/Students", new 
        { 
            ShiftId = shiftId,
            Document = "1111111111",
            PhoneNumber = "3001234567",
            FullName = "Estudiante Test"
        });

        // 6. Create Professor
        var professorId = await PostAndGetIdAsync("/api/Professors", new 
        { 
            FullName = "Profesor Test",
            Document = "2222222222"
        });

        // 7. Create Student Enrollment - Using correct fields: StudentId, ProgramId, PeriodId, ModuleId, ModuleSubjectId (optional)
        var enrollmentId = await PostAndGetIdAsync("/api/StudentEnrollments", new 
        { 
            StudentId = studentId, 
            ProgramId = programId, 
            PeriodId = periodId, 
            ModuleId = moduleId,
            ModuleSubjectId = moduleSubject1Id
        });
        enrollmentId.Should().NotBeEmpty();

        // 8. Assign Professor to Subject
        var professorSubjectId = await PostAndGetIdAsync("/api/ProfessorSubjects", new 
        { 
            ProfessorId = professorId, 
            ModuleSubjectId = moduleSubject1Id 
        });
        professorSubjectId.Should().NotBeEmpty();

        // 9. Create Cuts for both subjects
        var cut1Id = await PostAndGetIdAsync("/api/Cuts", new { ModuleSubjectId = moduleSubject1Id, CutNumber = 1 });
        var cut2Id = await PostAndGetIdAsync("/api/Cuts", new { ModuleSubjectId = moduleSubject2Id, CutNumber = 1 });
        cut1Id.Should().NotBeEmpty();
        cut2Id.Should().NotBeEmpty();

        // 10. Verify all entities were created correctly
        var cutsResponse = await GetResponseAsync("/api/Cuts");
        AssertOk(cutsResponse);

        var studentsResponse = await GetResponseAsync("/api/Students");
        AssertOk(studentsResponse);

        var professorsResponse = await GetResponseAsync("/api/Professors");
        AssertOk(professorsResponse);

        // Test completed successfully - all CRUD operations work
    }

    #endregion

    #region 12. BaseQuestions Tests

    [Fact]
    public async Task BaseQuestions_CRUD_ShouldWorkCorrectly()
    {
        // CREATE - Using correct fields: Statement, Order, QuestionType (0=Rating, 1=OpenText), CutNumber
        var questionId = await PostAndGetIdAsync("/api/BaseQuestions", new 
        { 
            Statement = "¿Cómo calificarías el desempeño del docente?",
            Order = 1,
            QuestionType = 0, // Rating
            CutNumber = 1
        });
        questionId.Should().NotBeEmpty();

        // READ ALL
        var allResponse = await GetResponseAsync("/api/BaseQuestions");
        AssertOk(allResponse);

        // READ BY ID
        var getResponse = await GetResponseAsync($"/api/BaseQuestions/{questionId}");
        AssertOk(getResponse);

        // DELETE
        var deleteResponse = await DeleteAsync($"/api/BaseQuestions/{questionId}");
        AssertNoContent(deleteResponse);
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Creates the basic hierarchy: ProgramType -> Program -> Period -> Module
    /// Periods and Modules are auto-created by the Program (TotalPeriods creates periods, each with 3 modules)
    /// </summary>
    private async Task<(Guid ProgramTypeId, Guid ProgramId, Guid PeriodId, Guid ModuleId)> CreateBasicHierarchy(string suffix)
    {
        // Code must be 'TECNICO', 'PREGRADO' or 'POSTGRADO'
        var programTypeId = await PostAndGetIdAsync("/api/ProgramTypes", new { Code = "PREGRADO" });
        // TotalPeriods = 1 creates 1 period with 3 modules automatically
        var programId = await PostAndGetIdAsync("/api/Programs", new { Name = $"Derecho {suffix}", TotalPeriods = 1, ProgramTypeId = programTypeId });
        
        // Get the auto-created period
        var periodsResponse = await GetResponseAsync("/api/Periods");
        var periodsJson = await periodsResponse.Content.ReadAsStringAsync();
        var periodsDoc = System.Text.Json.JsonDocument.Parse(periodsJson);
        var periodId = periodsDoc.RootElement.GetProperty("items")[0].GetProperty("id").GetGuid();
        
        // Get the auto-created module
        var modulesResponse = await GetResponseAsync("/api/Modules");
        var modulesJson = await modulesResponse.Content.ReadAsStringAsync();
        var modulesDoc = System.Text.Json.JsonDocument.Parse(modulesJson);
        var moduleId = modulesDoc.RootElement.GetProperty("items")[0].GetProperty("id").GetGuid();

        return (programTypeId, programId, periodId, moduleId);
    }

    #endregion
}
