using Application.UseCase.SubjectSummaries.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SubjectSummaryInfoController : ControllerBase
{
    private readonly ISender _sender;

    public SubjectSummaryInfoController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("subjects-needing-summary")]
    public Task<ActionResult> GetSubjectsWithCompletedCuts(
        CancellationToken cancellationToken = default)
    {
        // Esta funcionalidad requeriría una nueva query que aún no está implementada
        // Por ahora, se puede implementar la lógica directamente en el frontend o a través
        // de combinación de los endpoints existentes
        return Task.FromResult<ActionResult>(Ok(new {
            message = "Endpoint disponible para funcionalidad de resumen de materia",
            endpoints = new {
                generate_missing = "POST /api/SubjectSummaryGenerator/generate-missing",
                get_existing_summaries = "GET /api/subject-summaries"
            }
        }));
    }
}