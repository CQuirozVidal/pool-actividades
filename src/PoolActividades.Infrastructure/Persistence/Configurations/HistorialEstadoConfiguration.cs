using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PoolActividades.Domain.Entities;  

namespace PoolActividades.Infrastructure.Persistence.Configurations;

public class HistorialEstadoConfiguration : IEntityTypeConfiguration<HistorialEstado> 
{
    public void Configure(EntityTypeBuilder<HistorialEstado> builder) 
    {
        builder.ToTable("HistorialEstado");

        builder.HasKey(h => h.Id);
        builder.Property(h => h.EstadoAnterior).HasConversion<string>().HasMaxLength(30);
        builder.Property(h => h.EstadoNuevo).HasConversion<string>().HasMaxLength(30);
        builder.Property(h => h.Comentario).HasMaxLength(500);

        builder.HasOne(h => h.Postulacion)
               .WithMany(p => p.Historial)
               .HasForeignKey(h => h.PostulacionId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(h => h.Funcionario)
               .WithMany()
               .HasForeignKey(h => h.FuncionarioId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}