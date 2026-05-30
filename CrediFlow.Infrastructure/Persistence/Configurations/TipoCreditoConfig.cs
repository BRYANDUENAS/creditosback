using CrediFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrediFlow.Infrastructure.Persistence.Configurations;

public class TipoCreditoConfig : IEntityTypeConfiguration<TipoCredito>
{
    public void Configure(EntityTypeBuilder<TipoCredito> b)
    {
        b.ToTable("TipoCredito");
        b.HasKey(x => x.Codigo);
        b.Property(x => x.Codigo).HasColumnName("Codigo").HasMaxLength(15).IsRequired();
        b.Property(x => x.Nombre).HasColumnName("Nombre").HasMaxLength(60).IsRequired();
    }
}
