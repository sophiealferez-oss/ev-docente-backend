using Application.UseCase.EvaluationSessions.Commands.Create;
using Application.UseCase.EvaluationSessions.Commands.Delete;
using Application.UseCase.EvaluationSessions.Commands.Update;
using Application.UseCase.EvaluationSessions.Queries.GetById;
using Application.UseCase.EvaluationSessions.Queries.GetAll;
using Domain.Common.Querying;
using Domain.Entities.EvaluationSessions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EvaluationSessionController : BaseController
{
    private readonly ISender _sender;

    public EvaluationSessionController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters pagination, [FromQuery] string? status, CancellationToken cancellationToken)
    {
        var query = new GetAllEvaluationSessionsQuery(pagination, status);
        var result = await _sender.Send(query, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetEvaluationSessionByIdQuery(id);
        var result = await _sender.Send(query, cancellationToken);

        return result.Match<IActionResult>(
            session => Ok(session),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEvaluationSessionCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            id => CreatedAtAction(nameof(GetById), new { id = id }, id),
            errors => Problem(errors));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEvaluationSessionRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateEvaluationSessionCommand(
            id,
            request.Status,
            request.ScheduledDateTime,
            request.ScheduleExpiresAt);

        var result = await _sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteEvaluationSessionCommand(id);
        var result = await _sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }

}

public record UpdateEvaluationSessionRequest(
    string Status,
    DateTime? ScheduledDateTime = null,
    DateTime? ScheduleExpiresAt = null);