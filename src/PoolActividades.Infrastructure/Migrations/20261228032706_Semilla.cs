using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PoolActividades.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Semilla : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Pool",
                columns: new[] { "Id", "FechaApertura", "FechaCierre", "Nombre" },
                values: new object[] { 1, new DateOnly(2026, 12, 21), new DateOnly(2027, 1, 9), "Talleres de verano 2027" });

            migrationBuilder.InsertData(
                table: "Requisito",
                columns: new[] { "Id", "Descripcion", "Operador", "Tipo", "Valor" },
                values: new object[,]
                {
                    { 1, "Antigüedad mínima de 1 año", "MayorOIgual", "Antiguedad", 1 },
                    { 2, "No pertenecer a la unidad Biblioteca", "NoPertenece", "Unidad", 1 }
                });

            migrationBuilder.InsertData(
                table: "Unidad",
                columns: new[] { "Id", "Activa", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "Biblioteca" },
                    { 2, true, "Recursos Humanos" },
                    { 3, true, "Informática" },
                    { 4, true, "Atención de Público" },
                    { 5, true, "Finanzas" }
                });

            migrationBuilder.InsertData(
                table: "Actividad",
                columns: new[] { "Id", "Cupos", "FechaInicio", "FechaTermino", "Nombre", "PoolId" },
                values: new object[,]
                {
                    { 1, 12, new DateOnly(2027, 1, 18), new DateOnly(2027, 2, 12), "Taller de lectura", 1 },
                    { 2, 15, new DateOnly(2027, 1, 19), new DateOnly(2027, 2, 11), "Cocina saludable", 1 },
                    { 3, 10, new DateOnly(2027, 1, 18), new DateOnly(2027, 2, 5), "Pausas activas y yoga", 1 },
                    { 4, 14, new DateOnly(2027, 1, 25), new DateOnly(2027, 2, 8), "Primeros auxilios básicos", 1 },
                    { 5, 10, new DateOnly(2027, 1, 20), new DateOnly(2027, 2, 17), "Inglés para atención de público", 1 }
                });

            migrationBuilder.InsertData(
                table: "Funcionario",
                columns: new[] { "Id", "Activo", "Correo", "Estamento", "FechaIngreso", "FechaNacimiento", "Nombre", "UnidadId" },
                values: new object[,]
                {
                    { 1, true, "ana.soto@ejemplo.cl", "Profesional", new DateOnly(2019, 3, 1), new DateOnly(1988, 3, 14), "Ana Soto", 2 },
                    { 2, true, "luis.rojas@ejemplo.cl", "Tecnico", new DateOnly(2022, 8, 16), new DateOnly(1992, 7, 2), "Luis Rojas", 3 },
                    { 3, true, "marta.perez@ejemplo.cl", "Administrativo", new DateOnly(2015, 1, 5), new DateOnly(1985, 11, 23), "Marta Pérez", 1 },
                    { 4, true, "diego.fuentes@ejemplo.cl", "Auxiliar", new DateOnly(2026, 6, 1), new DateOnly(1995, 5, 30), "Diego Fuentes", 4 },
                    { 5, true, "carla.munoz@ejemplo.cl", "Directivo", new DateOnly(2010, 4, 12), new DateOnly(1980, 9, 8), "Carla Muñoz", 5 }
                });

            migrationBuilder.InsertData(
                table: "ActividadRequisito",
                columns: new[] { "ActividadId", "RequisitoId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 2, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actividad",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Actividad",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Actividad",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ActividadRequisito",
                keyColumns: new[] { "ActividadId", "RequisitoId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "ActividadRequisito",
                keyColumns: new[] { "ActividadId", "RequisitoId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "ActividadRequisito",
                keyColumns: new[] { "ActividadId", "RequisitoId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "Funcionario",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Funcionario",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Funcionario",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Funcionario",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Funcionario",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Actividad",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Actividad",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Requisito",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Requisito",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Unidad",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Unidad",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Unidad",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Unidad",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Unidad",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Pool",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
