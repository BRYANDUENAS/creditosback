using CrediFlow.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CrediFlow.Application.Features.TipoCredito;

public record TipoCreditoDto(string Codigo, string Nombre);

public record GetTiposCreditoQuery() : IRequest<List<TipoCreditoDto>>;

public class GetTiposCreditoQueryHandler : IRequestHandler<GetTiposCreditoQuery, List<TipoCreditoDto>>
{
    private readonly ICrediFlowDbContext _db;
    public GetTiposCreditoQueryHandler(ICrediFlowDbContext db) { _db = db; }

    public async Task<List<TipoCreditoDto>> Handle(GetTiposCreditoQuery req, CancellationToken ct)
    {
        return await _db.TiposCredito
            .AsNoTracking()
            .OrderBy(x => x.Codigo)
            .Select(x => new TipoCreditoDto(x.Codigo, x.Nombre))
            .ToListAsync(ct);
    }
}
