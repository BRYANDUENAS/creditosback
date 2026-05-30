using CrediFlow.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CrediFlow.Application.Features.Dashboard;

public record DashboardStatsDto(
    int TotalOperaciones,
    decimal MontoTotal,
    double PorcentajeAprobacion,
    int OperacionesMesActual,
    List<SerieMensualDto> SerieMensual,
    List<PorTipoDto> PorTipo,
    List<PorEstadoDto> PorEstado
);

public record SerieMensualDto(string Mes, int Aprobadas, int Otras, int Total);
public record PorTipoDto(string Tipo, int Cantidad, decimal Monto);
public record PorEstadoDto(string Estado, int Cantidad, string? Color);

public record GetDashboardStatsQuery() : IRequest<DashboardStatsDto>;

public class GetDashboardStatsQueryHandler : IRequestHandler<GetDashboardStatsQuery, DashboardStatsDto>
{
    private readonly ICrediFlowDbContext _db;
    public GetDashboardStatsQueryHandler(ICrediFlowDbContext db) { _db = db; }

    public async Task<DashboardStatsDto> Handle(GetDashboardStatsQuery req, CancellationToken ct)
    {
        var ops = await _db.Operaciones
            .Include(x => x.TipoCredito)
            .Include(x => x.Estado)
            .AsNoTracking()
            .ToListAsync(ct);

        var total = ops.Count;
        var montoTotal = ops.Sum(x => x.Monto);
        var aprobadas = ops.Count(x => x.EstadoCodigo == "APR");
        var porcAprob = total == 0 ? 0 : Math.Round((double)aprobadas / total * 100, 1);

        var hoy = DateTime.Today;
        var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);
        var opsMes = ops.Count(x => x.FechaInicio >= inicioMes);

        var meses = Enumerable.Range(0, 10)
            .Select(i => hoy.AddMonths(-9 + i))
            .Select(d => new { Year = d.Year, Month = d.Month, Label = d.ToString("MMM yy") })
            .ToList();

        var serie = meses.Select(m =>
        {
            var enMes = ops.Where(o => o.FechaInicio.Year == m.Year && o.FechaInicio.Month == m.Month).ToList();
            var apr = enMes.Count(o => o.EstadoCodigo == "APR");
            return new SerieMensualDto(m.Label, apr, enMes.Count - apr, enMes.Count);
        }).ToList();

        var porTipo = ops.GroupBy(x => x.TipoCredito?.Nombre ?? x.TipoCreditoCodigo)
            .Select(g => new PorTipoDto(g.Key, g.Count(), g.Sum(x => x.Monto)))
            .OrderByDescending(x => x.Cantidad)
            .ToList();

        var porEstado = ops.GroupBy(x => new { Nombre = x.Estado?.Nombre ?? x.EstadoCodigo, Color = x.Estado?.Color })
            .Select(g => new PorEstadoDto(g.Key.Nombre, g.Count(), g.Key.Color))
            .OrderByDescending(x => x.Cantidad)
            .ToList();

        return new DashboardStatsDto(total, montoTotal, porcAprob, opsMes, serie, porTipo, porEstado);
    }
}
