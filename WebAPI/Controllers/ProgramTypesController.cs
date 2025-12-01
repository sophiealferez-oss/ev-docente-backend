
using Application.UseCase.ProgramTypes.Commands.Create;
using Application.UseCase.ProgramTypes.Commands.Delete;
using Application.UseCase.ProgramTypes.Queries.GetAll;
using Application.UseCase.ProgramTypes.Queries.GetById;
using Domain.Common.Querying;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProgramTypesController : BaseController
{
    private readonly IMediator _mediator;

    public ProgramTypesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters pagination)
    {
        var query = new GetAllProgramTypesQuery(pagination);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetProgramTypeByIdQuery(id);
        var result = await _mediator.Send(query);
        return result.Match<IActionResult>(
            programType => Ok(programType),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProgramTypeCommand command)
    {
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            id => CreatedAtAction(nameof(GetById), new { id = id }, command),
            errors => Problem(errors));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteProgramTypeCommand(id);
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }
}
