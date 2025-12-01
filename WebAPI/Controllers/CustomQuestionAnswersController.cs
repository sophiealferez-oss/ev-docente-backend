
using Application.UseCase.CustomQuestionAnswers.Commands.Create;
using Application.UseCase.CustomQuestionAnswers.Commands.Delete;
using Application.UseCase.CustomQuestionAnswers.Commands.Update;
using Application.UseCase.CustomQuestionAnswers.Queries.GetAll;
using Application.UseCase.CustomQuestionAnswers.Queries.GetById;
using Domain.Common.Querying;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomQuestionAnswersController : BaseController
{
    private readonly IMediator _mediator;

    public CustomQuestionAnswersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters pagination)
    {
        var query = new GetAllCustomQuestionAnswersQuery(pagination);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetCustomQuestionAnswerByIdQuery(id);
        var result = await _mediator.Send(query);
        return result.Match<IActionResult>(
            answer => Ok(answer),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomQuestionAnswerCommand command)
    {
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            id => CreatedAtAction(nameof(GetById), new { id = id }, command),
            errors => Problem(errors));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomQuestionAnswerCommand command)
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
        var command = new DeleteCustomQuestionAnswerCommand(id);
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }
}
