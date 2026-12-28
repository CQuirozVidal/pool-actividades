using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PoolActividades.Domain.Entities;

namespace PoolActividades.Infrastructure.Persistence.Configurations;

public class PostulacionConfiguration : IEntityTypeConfiguration<Postulacion> 
{
    public void Configure(EntityTypeBuilder<Postulacion> builder) 
    {
        builder.ToTable("Postulacion");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Estado).HasConversion<string>().HasMaxLength(30);

        builder.HasIndex(p => new { p.FuncionarioId, p.ActividadId }).IsUnique();

        builder.HasOne(p => p.Funcionario)
               .WithMany()
               .HasForeignKey(p => p.FuncionarioId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Actividad)
               .WithMany()
               .HasForeignKey(p => p.ActividadId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}