using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PoolActividades.Domain.Entities;

namespace PoolActividades.Infrastructure.Persistence.Configurations;

public class EvaluacionRequisitoConfiguration : IEntityTypeConfiguration<EvaluacionRequisito> 
{
    public void Configure(EntityTypeBuilder<EvaluacionRequisito> builder) 
    {
        builder.ToTable("EvaluacionRequisito");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Motivo).IsRequired().HasMaxLength(300);

        builder.HasOne(e => e.Postulacion)
               .WithMany(p => p.Evaluaciones)
               .HasForeignKey(e => e.PostulacionId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Requisito)
               .WithMany()
               .HasForeignKey(e => e.RequisitoId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}