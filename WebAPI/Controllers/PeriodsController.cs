using Application.UseCase.Periods.Commands.Create;
using Application.UseCase.Periods.Commands.Delete;
using Application.UseCase.Periods.Commands.Update;
using Application.UseCase.Periods.Queries.GetAll;
using Application.UseCase.Periods.Queries.GetById;
using Domain.Common.Querying;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PeriodsController : BaseController
{
    private readonly IMediator _mediator;

    public PeriodsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters pagination, [FromQuery] FilterParameters? filters)
    {
        var query = new GetAllPeriodsQuery(pagination, filters ?? new FilterParameters());
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetPeriodByIdQuery(id);
        var result = await _mediator.Send(query);
        return result.Match<IActionResult>(
            period => Ok(period),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePeriodCommand command)
    {
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            id => CreatedAtAction(nameof(GetById), new { id = id }, command),
            errors => Problem(errors));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePeriodCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeletePeriodCommand(id);
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }
}