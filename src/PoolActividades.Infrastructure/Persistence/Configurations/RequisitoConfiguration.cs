using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PoolActividades.Domain.Entities;

namespace PoolActividades.Infrastructure.Persistence.Configurations;

public class RequisitoConfiguration : IEntityTypeConfiguration<Requisito> 
{
    public void Configure(EntityTypeBuilder<Requisito> builder) 
    {
        builder.ToTable("Requisito");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Descripcion).IsRequired().HasMaxLength(200);
        builder.Property(r => r.Tipo).HasConversion<string>().HasMaxLength(20);
        builder.Property(r => r.Operador).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(r => new { r.Tipo, r.Operador, r.Valor }).IsUnique();
    }
}