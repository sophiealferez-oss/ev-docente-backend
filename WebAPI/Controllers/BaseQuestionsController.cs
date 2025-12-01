using Application.UseCase.BaseQuestions.Commands.Create;
using Application.UseCase.BaseQuestions.Commands.Delete;
using Application.UseCase.BaseQuestions.Commands.Update;
using Application.UseCase.BaseQuestions.Queries.GetAll;
using Application.UseCase.BaseQuestions.Queries.GetById;
using Domain.Common.Querying;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BaseQuestionsController : BaseController
{
    private readonly IMediator _mediator;

    public BaseQuestionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters pagination, [FromQuery] FilterParameters? filters)
    {
        var query = new GetAllBaseQuestionsQuery(pagination, filters ?? new FilterParameters());
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetBaseQuestionByIdQuery(id);
        var result = await _mediator.Send(query);
        return result.Match<IActionResult>(
            question => Ok(question),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBaseQuestionCommand command)
    {
        var result = await _mediator.Send(command);
        return ((ErrorOr<Guid>)result).Match<IActionResult>(
            id => CreatedAtAction(nameof(GetById), new { id = id }, command),
            errors => Problem(errors));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBaseQuestionCommand command)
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
        var command = new DeleteBaseQuestionCommand(id);
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }
}