using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PoolActividades.Domain.Entities;

namespace PoolActividades.Infrastructure.Persistence.Configurations;

public class PoolConfiguration : IEntityTypeConfiguration<Pool> 
{
    public void Configure(EntityTypeBuilder<Pool> builder)
    {
        builder.ToTable("Pool", t => t.HasCheckConstraint("CK_Pool_Fechas", "[FechaCierre] > [FechaApertura]"));

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Nombre).IsRequired().HasMaxLength(150);
    }
}