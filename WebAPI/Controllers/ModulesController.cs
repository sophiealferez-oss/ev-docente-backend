using Application.UseCase.Modules.Commands.Create;
using Application.UseCase.Modules.Commands.Delete;
using Application.UseCase.Modules.Commands.Update;
using Application.UseCase.Modules.Queries.GetAll;
using Application.UseCase.Modules.Queries.GetById;
using Domain.Common.Querying;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ModulesController : BaseController
{
    private readonly IMediator _mediator;

    public ModulesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters pagination, [FromQuery] FilterParameters? filters)
    {
        var query = new GetAllModulesQuery(pagination, filters ?? new FilterParameters());
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetModuleByIdQuery(id);
        var result = await _mediator.Send(query);
        return result.Match<IActionResult>(
            module => Ok(module),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateModuleCommand command)
    {
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            id => CreatedAtAction(nameof(GetById), new { id = id }, command),
            errors => Problem(errors));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateModuleCommand command)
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
        var command = new DeleteModuleCommand(id);
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }
}