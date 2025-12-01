
using Application.UseCase.Professors.Commands.Create;
using Application.UseCase.Professors.Commands.Delete;
using Application.UseCase.Professors.Commands.Update;
using Application.UseCase.Professors.Queries.GetAll;
using Application.UseCase.Professors.Queries.GetById;
using Domain.Common.Querying;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfessorsController : BaseController
{
    private readonly IMediator _mediator;

    public ProfessorsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters pagination, [FromQuery] FilterParameters? filters)
    {
        var query = new GetAllProfessorsQuery(pagination, filters ?? new FilterParameters());
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetProfessorByIdQuery(id);
        var result = await _mediator.Send(query);
        return result.Match<IActionResult>(
            professor => Ok(professor),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProfessorCommand command)
    {
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            id => CreatedAtAction(nameof(GetById), new { id = id }, command),
            errors => Problem(errors));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProfessorCommand command)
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
        var command = new DeleteProfessorCommand(id);
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }
}
