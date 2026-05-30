using CrediFlow.Application.Features.IA;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CrediFlow.API.Controllers;

public record ChatRequest(string Pregunta);

[ApiController]
[Route("api/ia")]
public class IAController : ControllerBase
{
    private readonly IMediator _mediator;
    public IAController(IMediator mediator) { _mediator = mediator; }

    [HttpPost("chat")]
    public async Task<ActionResult<ChatRespuestaDto>> Chat([FromBody] ChatRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req?.Pregunta))
            return BadRequest("La pregunta es obligatoria.");
        return Ok(await _mediator.Send(new ChatCommand(req.Pregunta), ct));
    }

    [HttpPost("analizar-riesgo/{operacionId:int}")]
    public async Task<ActionResult<string>> AnalizarRiesgo(int operacionId, CancellationToken ct)
        => Ok(new { analisis = await _mediator.Send(new AnalizarRiesgoCommand(operacionId), ct) });
}
