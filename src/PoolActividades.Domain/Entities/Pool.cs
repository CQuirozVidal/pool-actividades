namespace PoolActividades.Domain.Entities; 

public class Pool
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateOnly FechaApertura { get; set; }
    public DateOnly FechaCierre { get; set; }

    public ICollection<Actividad> Actividades { get; set; } = new List<Actividad>();
}
