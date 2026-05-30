using CrediFlow.Application.Features.Operaciones.Commands;
using CrediFlow.Application.Features.Operaciones.DTOs;
using CrediFlow.Application.Features.Operaciones.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CrediFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OperacionesController : ControllerBase
{
    private readonly IMediator _mediator;
    public OperacionesController(IMediator mediator) { _mediator = mediator; }

    [HttpGet]
    public async Task<ActionResult<List<OperacionDto>>> Get(
        [FromQuery] string? search,
        [FromQuery] string? tipoCredito,
        [FromQuery] string? estado,
        [FromQuery] DateTime? desde,
        [FromQuery] DateTime? hasta,
        CancellationToken ct)
        => Ok(await _mediator.Send(new GetOperacionesQuery(search, tipoCredito, estado, desde, hasta), ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OperacionDto>> GetById(int id, CancellationToken ct)
    {
        var op = await _mediator.Send(new GetOperacionByIdQuery(id), ct);
        return op is null ? NotFound() : Ok(op);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] OperacionCreateDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateOperacionCommand(dto), ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] OperacionUpdateDto dto, CancellationToken ct)
    {
        dto.OperacionID = id;
        var ok = await _mediator.Send(new UpdateOperacionCommand(dto), ct);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var ok = await _mediator.Send(new DeleteOperacionCommand(id), ct);
        return ok ? NoContent() : NotFound();
    }
}
