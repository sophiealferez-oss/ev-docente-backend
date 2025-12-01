
using Application.UseCase.ProfessorSubjects.Commands.Create;
using Application.UseCase.ProfessorSubjects.Commands.Delete;
using Application.UseCase.ProfessorSubjects.Queries.GetAll;
using Application.UseCase.ProfessorSubjects.Queries.GetById;
using Domain.Common.Querying;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfessorSubjectsController : BaseController
{
    private readonly IMediator _mediator;

    public ProfessorSubjectsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters pagination, [FromQuery] FilterParameters? filters)
    {
        var query = new GetAllProfessorSubjectsQuery(pagination, filters ?? new FilterParameters());
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetProfessorSubjectByIdQuery(id);
        var result = await _mediator.Send(query);
        return result.Match<IActionResult>(
            subject => Ok(subject),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProfessorSubjectCommand command)
    {
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            id => CreatedAtAction(nameof(GetById), new { id = id }, command),
            errors => Problem(errors));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteProfessorSubjectCommand(id);
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }
}
