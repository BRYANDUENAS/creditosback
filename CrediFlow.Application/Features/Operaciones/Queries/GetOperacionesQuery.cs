using AutoMapper;
using CrediFlow.Application.Common.Interfaces;
using CrediFlow.Application.Features.Operaciones.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CrediFlow.Application.Features.Operaciones.Queries;

public record GetOperacionesQuery(
    string? Search = null,
    string? TipoCredito = null,
    string? Estado = null,
    DateTime? Desde = null,
    DateTime? Hasta = null
) : IRequest<List<OperacionDto>>;

public class GetOperacionesQueryHandler : IRequestHandler<GetOperacionesQuery, List<OperacionDto>>
{
    private readonly ICrediFlowDbContext _db;
    private readonly IMapper _mapper;

    public GetOperacionesQueryHandler(ICrediFlowDbContext db, IMapper mapper)
    {
        _db = db; _mapper = mapper;
    }

    public async Task<List<OperacionDto>> Handle(GetOperacionesQuery req, CancellationToken ct)
    {
        var q = _db.Operaciones
            .Include(x => x.TipoCredito)
            .Include(x => x.Estado)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(req.Search))
        {
            var s = req.Search.Trim();
            q = q.Where(x => x.Nombre.Contains(s) || x.Identificacion.Contains(s));
        }
        if (!string.IsNullOrWhiteSpace(req.TipoCredito))
            q = q.Where(x => x.TipoCreditoCodigo == req.TipoCredito);
        if (!string.IsNullOrWhiteSpace(req.Estado))
            q = q.Where(x => x.EstadoCodigo == req.Estado);
        if (req.Desde.HasValue)
            q = q.Where(x => x.FechaInicio >= req.Desde.Value);
        if (req.Hasta.HasValue)
            q = q.Where(x => x.FechaInicio <= req.Hasta.Value);

        var lista = await q.OrderByDescending(x => x.FechaRegistro).ToListAsync(ct);
        return _mapper.Map<List<OperacionDto>>(lista);
    }
}
