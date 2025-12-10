using Application.UseCase.ModuleSubjects.Commands.Create;
using Application.UseCase.ModuleSubjects.Commands.Delete;
using Application.UseCase.ModuleSubjects.Commands.Update;
using Application.UseCase.ModuleSubjects.Queries.GetAll;
using Application.UseCase.ModuleSubjects.Queries.GetById;
using Domain.Common.Querying;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ModuleSubjectsController : BaseController
{
    private readonly IMediator _mediator;

    public ModuleSubjectsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters pagination, [FromQuery] FilterParameters? filters)
    {
        var query = new GetAllModuleSubjectsQuery(pagination, filters ?? new FilterParameters());
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetModuleSubjectByIdQuery(id);
        var result = await _mediator.Send(query);
        return result.Match<IActionResult>(
            moduleSubject => Ok(moduleSubject),
            errors => Problem(errors));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateModuleSubjectCommand command)
    {
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            id => CreatedAtAction(nameof(GetById), new { id = id }, command),
            errors => Problem(errors));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateModuleSubjectCommand command)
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
        var command = new DeleteModuleSubjectCommand(id);
        var result = await _mediator.Send(command);
        return result.Match<IActionResult>(
            _ => NoContent(),
            errors => Problem(errors));
    }
}