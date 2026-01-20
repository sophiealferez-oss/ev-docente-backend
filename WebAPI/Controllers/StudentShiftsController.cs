using Application.UseCase.StudentShifts.Commands.Create;
using Application.UseCase.StudentShifts.Commands.Delete;
using Application.UseCase.StudentShifts.Commands.Update;
using Application.UseCase.StudentShifts.Queries.GetAll;
using Application.UseCase.StudentShifts.Queries.GetById;
using Domain.Common.Querying;
using MediatR;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentShiftsController : BaseController
{
    private readonly IMediator _mediator;

    public StudentShiftsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters pagination)
    {
        var query = new GetAllStudentShiftsQuery(pagination);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetStudentShiftByIdQuery(id);
        var result = await _mediator.Send(query);
        return result.Match<IActionResult>(
            studentShift => Ok(studentShift),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStudentShiftCommand command)
    {
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            id => CreatedAtAction(nameof(GetById), new { id = id }, command),
            errors => Problem(errors));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStudentShiftCommand command)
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
        var command = new DeleteStudentShiftCommand(id);
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }
}

