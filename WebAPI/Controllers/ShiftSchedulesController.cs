using Application.UseCase.ShiftSchedules.Commands.Close;
using Application.UseCase.ShiftSchedules.Commands.Create;
using Application.UseCase.ShiftSchedules.Commands.Update;
using Application.UseCase.ShiftSchedules.Queries.GetAll;
using Application.UseCase.ShiftSchedules.Queries.GetById;
using Domain.Common.Querying;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/shift-schedules")]
public class ShiftSchedulesController : BaseController
{
    private readonly ISender _sender;

    public ShiftSchedulesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters pagination, CancellationToken cancellationToken)
    {
        var query = new GetAllShiftSchedulesQuery(pagination);
        var result = await _sender.Send(query, cancellationToken);

        return result.Match<IActionResult>(
            response => Ok(response),
            errors => Problem(errors));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetShiftScheduleByIdQuery(id);
        var result = await _sender.Send(query, cancellationToken);

        return result.Match<IActionResult>(
            response => Ok(response),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateShiftScheduleCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            id => CreatedAtAction(nameof(GetById), new { id = id }, id),
            errors => Problem(errors));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateShiftScheduleRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateShiftScheduleCommand(
            id,
            request.CutId,
            request.SubjectOrder,
            request.ScheduledDate,
            request.ClassStartTime,
            request.ClassEndTime,
            request.EvaluationSendMinutesBefore);

        var result = await _sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }

    [HttpPost("{id:guid}/close")]
    public async Task<IActionResult> Close(Guid id, CancellationToken cancellationToken)
    {
        var command = new CloseShiftScheduleCommand(id);
        var result = await _sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }
}

public record UpdateShiftScheduleRequest(
    Guid? CutId,
    int SubjectOrder,
    DateOnly ScheduledDate,
    TimeOnly ClassStartTime,
    TimeOnly ClassEndTime,
    int EvaluationSendMinutesBefore
);

