
using Application.UseCase.CustomQuestions.Commands.Create;
using Application.UseCase.CustomQuestions.Commands.Delete;
using Application.UseCase.CustomQuestions.Commands.Update;
using Application.UseCase.CustomQuestions.Queries.GetAll;
using Application.UseCase.CustomQuestions.Queries.GetById;
using Domain.Common.Querying;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomQuestionsController : BaseController
{
    private readonly IMediator _mediator;

    public CustomQuestionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters pagination)
    {
        var query = new GetAllCustomQuestionsQuery(pagination);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetCustomQuestionByIdQuery(id);
        var result = await _mediator.Send(query);
        return result.Match<IActionResult>(
            question => Ok(question),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomQuestionCommand command)
    {
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            id => CreatedAtAction(nameof(GetById), new { id = id }, command),
            errors => Problem(errors));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomQuestionCommand command)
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
        var command = new DeleteCustomQuestionCommand(id);
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }
}
