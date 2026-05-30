using CrediFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrediFlow.Application.Common.Interfaces;

public interface ICrediFlowDbContext
{
    DbSet<Operacion> Operaciones { get; }
    DbSet<TipoCredito> TiposCredito { get; }
    DbSet<EstadoOperacion> EstadosOperacion { get; }
    DbSet<ConversacionIA> ConversacionesIA { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
