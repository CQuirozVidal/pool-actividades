using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PoolActividades.Domain.Entities;

namespace PoolActividades.Infrastructure.Persistence.Configurations;

public class ActividadConfiguration : IEntityTypeConfiguration<Actividad>
{
    public void Configure(EntityTypeBuilder<Actividad> builder) 
    {
        builder.ToTable("Actividad", t =>
        {
            t.HasCheckConstraint("CK_Actividad_Cupos", "[Cupos] > 0");
            t.HasCheckConstraint("CK_Actividad_Fechas", "[FechaTermino] >= [FechaInicio]");
        });

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Nombre).IsRequired().HasMaxLength(150);

        builder.HasOne(a => a.Pool)
               .WithMany(p => p.Actividades)
               .HasForeignKey(a => a.PoolId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}