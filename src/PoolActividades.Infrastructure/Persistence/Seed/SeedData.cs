using Microsoft.EntityFrameworkCore;
using PoolActividades.Domain.Entities;
using PoolActividades.Domain.Enums;

namespace PoolActividades.Infrastructure.Persistence.Seed;

public static class SeedData
{
    public static void Aplicar(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Unidad>().HasData(
            new Unidad { Id = 1, Nombre = "Biblioteca", Activa = true },
            new Unidad { Id = 2, Nombre = "Recursos Humanos", Activa = true },
            new Unidad { Id = 3, Nombre = "Informática", Activa = true },
            new Unidad { Id = 4, Nombre = "Atención de Público", Activa = true },
            new Unidad { Id = 5, Nombre = "Finanzas", Activa = true });

        modelBuilder.Entity<Funcionario>().HasData(
            new Funcionario
            {
                Id = 1,
                Nombre = "Ana Soto",
                Estamento = Estamento.Profesional,
                FechaNacimiento = new DateOnly(1988, 3, 14),
                FechaIngreso = new DateOnly(2019, 3, 1),
                Correo = "ana.soto@ejemplo.cl",
                Activo = true,
                UnidadId = 2
            },
            new Funcionario
            {
                Id = 2,
                Nombre = "Luis Rojas",
                Estamento = Estamento.Tecnico,
                FechaNacimiento = new DateOnly(1992, 7, 2),
                FechaIngreso = new DateOnly(2022, 8, 16),
                Correo = "luis.rojas@ejemplo.cl",
                Activo = true,
                UnidadId = 3
            },
            new Funcionario
            {
                Id = 3,
                Nombre = "Marta Pérez",
                Estamento = Estamento.Administrativo,
                FechaNacimiento = new DateOnly(1985, 11, 23),
                FechaIngreso = new DateOnly(2015, 1, 5),
                Correo = "marta.perez@ejemplo.cl",
                Activo = true,
                UnidadId = 1
            },
            new Funcionario
            {
                Id = 4,
                Nombre = "Diego Fuentes",
                Estamento = Estamento.Auxiliar,
                FechaNacimiento = new DateOnly(1995, 5, 30),
                FechaIngreso = new DateOnly(2026, 6, 1),
                Correo = "diego.fuentes@ejemplo.cl",
                Activo = true,
                UnidadId = 4
            },
            new Funcionario
            {
                Id = 5,
                Nombre = "Carla Muñoz",
                Estamento = Estamento.Directivo,
                FechaNacimiento = new DateOnly(1980, 9, 8),
                FechaIngreso = new DateOnly(2010, 4, 12),
                Correo = "carla.munoz@ejemplo.cl",
                Activo = true,
                UnidadId = 5
            });

        modelBuilder.Entity<Pool>().HasData(
            new Pool
            {
                Id = 1,
                Nombre = "Talleres de verano 2027",
                FechaApertura = new DateOnly(2026, 12, 21),
                FechaCierre = new DateOnly(2027, 1, 9)
            });

        modelBuilder.Entity<Actividad>().HasData(
            new Actividad
            {
                Id = 1,
                Nombre = "Taller de lectura",
                Cupos = 12,
                PoolId = 1,
                FechaInicio = new DateOnly(2027, 1, 18),
                FechaTermino = new DateOnly(2027, 2, 12)
            },
            new Actividad
            {
                Id = 2,
                Nombre = "Cocina saludable",
                Cupos = 15,
                PoolId = 1,
                FechaInicio = new DateOnly(2027, 1, 19),
                FechaTermino = new DateOnly(2027, 2, 11)
            },
            new Actividad
            {
                Id = 3,
                Nombre = "Pausas activas y yoga",
                Cupos = 10,
                PoolId = 1,
                FechaInicio = new DateOnly(2027, 1, 18),
                FechaTermino = new DateOnly(2027, 2, 5)
            },
            new Actividad
            {
                Id = 4,
                Nombre = "Primeros auxilios básicos",
                Cupos = 14,
                PoolId = 1,
                FechaInicio = new DateOnly(2027, 1, 25),
                FechaTermino = new DateOnly(2027, 2, 8)
            },
            new Actividad
            {
                Id = 5,
                Nombre = "Inglés para atención de público",
                Cupos = 10,
                PoolId = 1,
                FechaInicio = new DateOnly(2027, 1, 20),
                FechaTermino = new DateOnly(2027, 2, 17)
            });

        modelBuilder.Entity<Requisito>().HasData(
            new Requisito
            {
                Id = 1,
                Descripcion = "Antigüedad mínima de 1 año",
                Tipo = TipoRequisito.Antiguedad,
                Operador = OperadorRequisito.MayorOIgual,
                Valor = 1
            },
            new Requisito
            {
                Id = 2,
                Descripcion = "No pertenecer a la unidad Biblioteca",
                Tipo = TipoRequisito.Unidad,
                Operador = OperadorRequisito.NoPertenece,
                Valor = 1
            });

        modelBuilder.Entity<ActividadRequisito>().HasData(
            new ActividadRequisito { ActividadId = 1, RequisitoId = 1 },
            new ActividadRequisito { ActividadId = 2, RequisitoId = 1 },
            new ActividadRequisito { ActividadId = 2, RequisitoId = 2 });
    }
}