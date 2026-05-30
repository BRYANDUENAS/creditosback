using CrediFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrediFlow.Infrastructure.Persistence.Configurations;

public class EstadoOperacionConfig : IEntityTypeConfiguration<EstadoOperacion>
{
    public void Configure(EntityTypeBuilder<EstadoOperacion> b)
    {
        b.ToTable("EstadoOperacion");
        b.HasKey(x => x.Codigo);
        b.Property(x => x.Codigo).HasColumnName("Codigo").HasMaxLength(15).IsRequired();
        b.Property(x => x.Nombre).HasColumnName("Nombre").HasMaxLength(60).IsRequired();
        b.Property(x => x.Color).HasColumnName("Color").HasMaxLength(7);
    }
}
