using CrediFlow.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CrediFlow.Application.Features.EstadoOperacion;

public record EstadoDto(string Codigo, string Nombre, string? Color);

public record GetEstadosQuery() : IRequest<List<EstadoDto>>;

public class GetEstadosQueryHandler : IRequestHandler<GetEstadosQuery, List<EstadoDto>>
{
    private readonly ICrediFlowDbContext _db;
    public GetEstadosQueryHandler(ICrediFlowDbContext db) { _db = db; }

    public async Task<List<EstadoDto>> Handle(GetEstadosQuery req, CancellationToken ct)
    {
        return await _db.EstadosOperacion
            .AsNoTracking()
            .OrderBy(x => x.Codigo)
            .Select(x => new EstadoDto(x.Codigo, x.Nombre, x.Color))
            .ToListAsync(ct);
    }
}
