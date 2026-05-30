using CrediFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrediFlow.Infrastructure.Persistence.Configurations;

public class ConversacionIAConfig : IEntityTypeConfiguration<ConversacionIA>
{
    public void Configure(EntityTypeBuilder<ConversacionIA> b)
    {
        b.ToTable("ConversacionesIA");
        b.HasKey(x => x.ConversacionID);
        b.Property(x => x.ConversacionID).ValueGeneratedOnAdd();
        b.Property(x => x.Pregunta).IsRequired();
        b.Property(x => x.Respuesta).IsRequired();
        b.Property(x => x.FechaCreacion).HasDefaultValueSql("getdate()");
    }
}
