using CrediFlow.Application.Common.Interfaces;
using CrediFlow.Application.Features.Operaciones.DTOs;
using MediatR;

namespace CrediFlow.Application.Features.Operaciones.Commands;

public record UpdateOperacionCommand(OperacionUpdateDto Dto) : IRequest<bool>;

public class UpdateOperacionCommandHandler : IRequestHandler<UpdateOperacionCommand, bool>
{
    private readonly ICrediFlowDbContext _db;
    public UpdateOperacionCommandHandler(ICrediFlowDbContext db) { _db = db; }

    public async Task<bool> Handle(UpdateOperacionCommand req, CancellationToken ct)
    {
        var entity = await _db.Operaciones.FindAsync(new object[] { req.Dto.OperacionID }, ct);
        if (entity is null) return false;

        entity.Identificacion = req.Dto.Identificacion;
        entity.Nombre = req.Dto.Nombre;
        entity.TipoCreditoCodigo = req.Dto.TipoCreditoCodigo;
        entity.Monto = req.Dto.Monto;
        entity.FechaInicio = req.Dto.FechaInicio;
        entity.PlazoMeses = req.Dto.PlazoMeses;
        entity.EstadoCodigo = req.Dto.EstadoCodigo;

        await _db.SaveChangesAsync(ct);
        return true;
    }
}
