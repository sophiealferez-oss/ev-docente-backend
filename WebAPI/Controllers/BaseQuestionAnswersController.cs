
using Application.UseCase.BaseQuestionAnswers.Commands.Create;
using Application.UseCase.BaseQuestionAnswers.Commands.Delete;
using Application.UseCase.BaseQuestionAnswers.Commands.Update;
using Application.UseCase.BaseQuestionAnswers.Queries.GetAll;
using Application.UseCase.BaseQuestionAnswers.Queries.GetById;
using Domain.Common.Querying;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BaseQuestionAnswersController : BaseController
{
    private readonly IMediator _mediator;

    public BaseQuestionAnswersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters pagination)
    {
        var query = new GetAllBaseQuestionAnswersQuery(pagination);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetBaseQuestionAnswerByIdQuery(id);
        var result = await _mediator.Send(query);
        return result.Match<IActionResult>(
            answer => Ok(answer),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBaseQuestionAnswerCommand command)
    {
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            id => CreatedAtAction(nameof(GetById), new { id = id }, command),
            errors => Problem(errors));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBaseQuestionAnswerCommand command)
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
        var command = new DeleteBaseQuestionAnswerCommand(id);
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }
}
