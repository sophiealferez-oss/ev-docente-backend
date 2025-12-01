using Application.UseCase.SubjectSummaries.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SubjectSummaryGeneratorController : ControllerBase
{
    private readonly ISender _sender;

    public SubjectSummaryGeneratorController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("generate-missing")]
    public async Task<ActionResult> GenerateMissingSubjectSummary(
        [FromBody] GenerateSubjectSummaryForSubjectCommand command,
        CancellationToken cancellationToken = default)
    {
        var result = await _sender.Send(command, cancellationToken);

        if (result.IsError)
        {
            return BadRequest(result.Errors);
        }

        return Ok(new { Message = "Subject summary generation completed successfully" });
    }
}