using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PoolActividades.Domain.Entities;

namespace PoolActividades.Infrastructure.Persistence.Configurations;

public class ActividadRequisitoConfiguration : IEntityTypeConfiguration<ActividadRequisito> 
{
    public void Configure(EntityTypeBuilder<ActividadRequisito> builder)
    {
        builder.ToTable("ActividadRequisito");

        builder.HasKey(ar => new { ar.ActividadId, ar.RequisitoId });

        builder.HasOne(ar => ar.Actividad)
               .WithMany(a => a.ActividadRequisitos)
               .HasForeignKey(ar => ar.ActividadId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ar => ar.Requisito)
               .WithMany(r => r.ActividadRequisitos)
               .HasForeignKey(ar => ar.RequisitoId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}