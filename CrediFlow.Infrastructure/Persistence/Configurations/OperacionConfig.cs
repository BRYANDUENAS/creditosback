using CrediFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrediFlow.Infrastructure.Persistence.Configurations;

public class OperacionConfig : IEntityTypeConfiguration<Operacion>
{
    public void Configure(EntityTypeBuilder<Operacion> b)
    {
        b.ToTable("Operaciones");
        b.HasKey(x => x.OperacionID);

        b.Property(x => x.OperacionID).HasColumnName("OperacionID").ValueGeneratedOnAdd();
        b.Property(x => x.Identificacion).HasColumnName("Identificacion").HasMaxLength(10).IsRequired();
        b.Property(x => x.Nombre).HasColumnName("Nombre").HasMaxLength(100).IsRequired();
        b.Property(x => x.TipoCreditoCodigo).HasColumnName("TipoCredito").HasMaxLength(15).IsRequired();
        b.Property(x => x.Monto).HasColumnName("Monto").HasColumnType("money");
        b.Property(x => x.FechaInicio).HasColumnName("FechaInicio").HasColumnType("date");
        b.Property(x => x.PlazoMeses).HasColumnName("PlazoMeses");
        b.Property(x => x.EstadoCodigo).HasColumnName("EstadoCodigo").HasMaxLength(15).IsRequired();
        b.Property(x => x.FechaRegistro).HasColumnName("FechaRegistro");

        b.Ignore(x => x.FechaFin);

        b.HasOne(x => x.TipoCredito)
            .WithMany(t => t.Operaciones)
            .HasForeignKey(x => x.TipoCreditoCodigo)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Estado)
            .WithMany(e => e.Operaciones)
            .HasForeignKey(x => x.EstadoCodigo)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
