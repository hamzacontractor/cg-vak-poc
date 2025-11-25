using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using POC.API.Models.Requests;
using POC.API.Models.Responses;
using POC.Application.Commands.EchoText;

namespace POC.API.Controllers;

/// <summary>
/// Controller for text operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TextController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TextController> _logger;

    public TextController(IMediator mediator, ILogger<TextController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Echo the provided text back to the caller
    /// </summary>
    /// <param name="request">Text to echo</param>
    /// <returns>Echoed text with timestamp</returns>
    [HttpPost("echo")]
    [ProducesResponseType(typeof(EchoTextResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Echo([FromBody] EchoTextRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var command = new EchoTextCommand { Text = request.Text };
        var result = await _mediator.Send(command);

        return Ok(new EchoTextResponse
        {
            EchoedText = result.Text,
            Timestamp = result.Timestamp
        });
    }
}
