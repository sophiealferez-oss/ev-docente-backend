
using ErrorOr;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
public class BaseController : ControllerBase
{
    protected IActionResult Problem(List<Error> errors)
    {
        // If you want to handle multiple errors, you can inspect them all.
        // For this example, we'll use the first error to determine the response.
        var firstError = errors[0];

        var statusCode = firstError.Type switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError,
        };

        var problemDetails = new
        {
            title = firstError.Description,
            status = statusCode,
            traceId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
        };

        return new ObjectResult(problemDetails)
        {
            StatusCode = statusCode,
        };
    }
}
