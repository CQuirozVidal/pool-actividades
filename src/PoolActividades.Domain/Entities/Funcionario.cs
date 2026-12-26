using PoolActividades.Domain.Enums;

namespace PoolActividades.Domain.Entities;

public class Funcionario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateOnly FechaIngreso { get; set; }
    public DateOnly FechaNacimiento { get; set; }
    public Estamento Estamento { get; set; }
    public string Correo { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public int UnidadId { get; set; }
    public Unidad Unidad { get; set; } = null!;

}