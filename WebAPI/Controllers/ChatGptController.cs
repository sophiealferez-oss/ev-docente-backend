using Application.UseCase.ChatGPT.EvaluateAnswer;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("chatgpt")]
public class ChatGptController : BaseController
{
    private readonly ISender _sender;

    public ChatGptController(ISender sender)
    {
        _sender = sender;
    }

    public sealed record EvaluateAnswerRequest(decimal Answer);

    /// <summary>
    /// Evaluates a student's answer using AI and provides token usage data.
    /// </summary>
    /// <param name="request">The answer to evaluate</param>
    /// <returns>Evaluation result with feedback and token usage</returns>
    [HttpPost("evaluate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> EvaluateAnswer(
        [FromBody] EvaluateAnswerRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Answer < 1 || request.Answer > 5)
        {
            return BadRequest("Answer must be a decimal value between 1 and 5.");
        }

        var command = new EvaluateAnswerCommand(request.Answer);
        var result = await _sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            value => Ok(value),
            errors => Problem(errors));
    }
}