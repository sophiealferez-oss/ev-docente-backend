using Application.UseCase.StudentEnrollments.Commands.Create;
using Application.UseCase.StudentEnrollments.Commands.Delete;
using Application.UseCase.StudentEnrollments.Commands.Update;
using Application.UseCase.StudentEnrollments.Queries.GetAll;
using Application.UseCase.StudentEnrollments.Queries.GetById;
using Domain.Common.Querying;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentEnrollmentsController : BaseController
{
    private readonly IMediator _mediator;

    public StudentEnrollmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters pagination, [FromQuery] StudentEnrollmentFilterParameters? filters)
    {
        var query = new GetAllStudentEnrollmentsQuery(pagination, filters ?? new StudentEnrollmentFilterParameters());
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetStudentEnrollmentByIdQuery(id);
        var result = await _mediator.Send(query);
        return result.Match<IActionResult>(
            enrollment => Ok(enrollment),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStudentEnrollmentCommand command)
    {
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            id => CreatedAtAction(nameof(GetById), new { id = id }, command),
            errors => Problem(errors));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStudentEnrollmentCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        var result = await _mediator.Send(command);

        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors)
        );
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteStudentEnrollmentCommand(id);
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }
}