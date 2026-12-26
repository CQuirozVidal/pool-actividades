using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PoolActividades.Domain.Entities;

namespace PoolActividades.Infrastructure.Persistence.Configurations;

public class FuncionarioConfiguration : IEntityTypeConfiguration<Funcionario>
{
    public void Configure(EntityTypeBuilder<Funcionario> builder)
    {
        builder.ToTable("Funcionario", t => t.HasCheckConstraint("CK_Funcionario_Ingreso", "[FechaIngreso] >= [FechaNacimiento]"));

        builder.HasKey(f => f.Id);
        builder.Property(f => f.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(f => f.Correo).IsRequired().HasMaxLength(200);
        builder.Property(f => f.Estamento).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(f => f.Unidad)
               .WithMany(u => u.Funcionarios)
               .HasForeignKey(f => f.UnidadId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
