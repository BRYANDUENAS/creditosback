using CrediFlow.Application.Features.EstadoOperacion;
using CrediFlow.Application.Features.TipoCredito;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CrediFlow.API.Controllers;

[ApiController]
[Route("api/catalogos")]
public class CatalogosController : ControllerBase
{
    private readonly IMediator _mediator;
    public CatalogosController(IMediator mediator) { _mediator = mediator; }

    [HttpGet("tipos-credito")]
    public async Task<ActionResult<List<TipoCreditoDto>>> GetTipos(CancellationToken ct)
        => Ok(await _mediator.Send(new GetTiposCreditoQuery(), ct));

    [HttpGet("estados")]
    public async Task<ActionResult<List<EstadoDto>>> GetEstados(CancellationToken ct)
        => Ok(await _mediator.Send(new GetEstadosQuery(), ct));
}
