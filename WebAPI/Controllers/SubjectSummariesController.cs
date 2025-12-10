using Application.UseCase.SubjectSummaries.Queries.GetAllSubjectSummaries;
using Domain.Common.Querying;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubjectSummariesController : BaseController
{
    private readonly IMediator _mediator;

    public SubjectSummariesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters pagination, [FromQuery] SubjectSummaryFilterParameters? filters)
    {
        var query = new GetAllSubjectSummariesQuery(pagination, filters ?? new SubjectSummaryFilterParameters());
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}