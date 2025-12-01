using Application.UseCase.Evaluations.AnswerBaseQuestion;
using Application.UseCase.Evaluations.AnswerCustomQuestion;
using Application.UseCase.Evaluations.GetNextEvaluationStep;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/evaluations")]
public class EvaluationsController : BaseController
{
    private readonly ISender _sender;

    public EvaluationsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("next-step")]
    public async Task<IActionResult> GetNextStep([FromQuery] GetNextEvaluationStepQuery query, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(query, cancellationToken);

        return result.Match<IActionResult>(
            response => Ok(response),
            errors => Problem(errors));
    }

    [HttpGet("check-availability/{studentId:guid}/{cutId:guid}")]
    public async Task<IActionResult> CheckAvailability(Guid studentId, Guid cutId, CancellationToken cancellationToken)
    {
        var query = new Application.UseCase.Evaluations.Queries.CheckAvailability.CheckEvaluationAvailabilityQuery(studentId, cutId);
        var result = await _sender.Send(query, cancellationToken);

        return result.Match<IActionResult>(
            response => Ok(response),
            errors => Problem(errors));
    }

    [HttpGet("current-status/{studentId:guid}")]
    public async Task<IActionResult> GetCurrentStatus(Guid studentId, CancellationToken cancellationToken)
    {
        var query = new Application.UseCase.Evaluations.Queries.GetCurrentStatus.GetCurrentStatusQuery(studentId);
        var result = await _sender.Send(query, cancellationToken);

        return result.Match<IActionResult>(
            response => Ok(response),
            errors => Problem(errors));
    }

    [HttpPost("answer-base-question")]
    public async Task<IActionResult> AnswerBaseQuestion([FromBody] AnswerBaseQuestionCommand? command, CancellationToken cancellationToken)
    {
        // Verificar si el modelo binding falló debido a un error de deserialización
        if (!ModelState.IsValid)
        {
            var errors = new Dictionary<string, string[]>();

            foreach (var error in ModelState)
            {
                var errorMessages = error.Value.Errors.Select(e => e.ErrorMessage).ToArray();
                errors.Add(error.Key, errorMessages);
            }

            // Si command es null pero hay errores en ModelState, es un problema de deserialización
            if (command == null && errors.Any())
            {
                return BadRequest(new
                {
                    type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                    title = "Invalid request body",
                    status = 400,
                    errors = errors,
                    traceId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                    message = "The request body could not be deserialized. Please check that all GUIDs are in valid format (8-4-4-4-12 hexadecimal characters) and all required fields are present."
                });
            }

            return BadRequest(new
            {
                type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                title = "Validation errors",
                status = 400,
                errors = errors,
                traceId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        if (command == null)
        {
            return BadRequest(new
            {
                type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                title = "Invalid request body",
                status = 400,
                errors = new Dictionary<string, string[]>
                {
                    { "command", new[] { "The request body is required and must be valid JSON." } }
                },
                traceId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        var result = await _sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            response => Ok(response),
            errors => Problem(errors));
    }

    [HttpPost("answer-custom-question")]
    public async Task<IActionResult> AnswerCustomQuestion([FromBody] AnswerCustomQuestionCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            response => Ok(response),
            errors => Problem(errors));
    }
}
