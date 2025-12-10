using Application.UseCase.Professors.Commands.AssociateShift;
using Application.UseCase.Professors.Commands.RemoveShift;
using Application.UseCase.Professors.Queries.GetProfessorShifts;
using Domain.Common.Querying;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfessorShiftsController : ControllerBase
{
    private readonly ISender _sender;

    public ProfessorShiftsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> AssociateProfessorWithShift([FromBody] AssociateProfessorShiftCommand command)
    {
        var result = await _sender.Send(command);
        return result.Match<IActionResult>(
            success => Ok(new { Id = success, Message = "Profesor asociado con turno exitosamente." }),
            errors => BadRequest(errors));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> RemoveProfessorShift([FromRoute] Guid id)
    {
        var command = new RemoveProfessorShiftCommand { ProfessorShiftId = id };
        var result = await _sender.Send(command);
        return result.Match<IActionResult>(
            success => success ?
                (IActionResult)Ok(new { Message = "Asociación profesor-turno eliminada exitosamente." }) :
                NotFound(new { Message = "Asociación profesor-turno no encontrada." }),
            errors => BadRequest(errors));
    }

    [HttpGet]
    public async Task<IActionResult> GetProfessorShifts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? professorId = null,
        [FromQuery] Guid? shiftId = null)
    {
        var query = new GetProfessorShiftsQuery
        {
            Filters = new FilterParameters
            {
                ProfessorId = professorId,
                ShiftId = shiftId
            },
            Pagination = new PaginationParameters
            {
                Page = page,
                PageSize = pageSize
            }
        };

        var result = await _sender.Send(query);
        return result.Match<IActionResult>(
            success => Ok(success),
            errors => BadRequest(errors));
    }
}