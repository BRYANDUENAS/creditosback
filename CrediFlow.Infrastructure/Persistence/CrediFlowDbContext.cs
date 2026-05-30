using CrediFlow.Application.Common.Interfaces;
using CrediFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrediFlow.Infrastructure.Persistence;

public class CrediFlowDbContext : DbContext, ICrediFlowDbContext
{
    public CrediFlowDbContext(DbContextOptions<CrediFlowDbContext> options) : base(options) { }

    public DbSet<Operacion> Operaciones => Set<Operacion>();
    public DbSet<TipoCredito> TiposCredito => Set<TipoCredito>();
    public DbSet<EstadoOperacion> EstadosOperacion => Set<EstadoOperacion>();
    public DbSet<ConversacionIA> ConversacionesIA => Set<ConversacionIA>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CrediFlowDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
