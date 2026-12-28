using Microsoft.EntityFrameworkCore;
using PoolActividades.Domain.Entities;
using PoolActividades.Infrastructure.Persistence.Seed;

namespace PoolActividades.Infrastructure.Persistence;

public class AppDbContext : DbContext 
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
    {
    }

    public DbSet<Unidad> Unidades => Set<Unidad>();
    public DbSet<Funcionario> Funcionarios => Set<Funcionario>();
    public DbSet<Pool> Pools => Set<Pool>();
    public DbSet<Actividad> Actividades => Set<Actividad>();
    public DbSet<Requisito> Requisitos => Set<Requisito>();
    public DbSet<ActividadRequisito> ActividadRequisitos => Set<ActividadRequisito>();
    public DbSet<Postulacion> Postulaciones => Set<Postulacion>();
    public DbSet<EvaluacionRequisito> EvaluacionesRequisito => Set<EvaluacionRequisito>();
    public DbSet<HistorialEstado> HistorialEstados => Set<HistorialEstado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) 
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        SeedData.Aplicar(modelBuilder);
    }
}