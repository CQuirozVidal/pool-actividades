namespace PoolActividades.Domain.Entities; 

public class Actividad
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Cupos { get; set; }
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaTermino { get; set; }

    public int PoolId { get; set; }
    public Pool Pool { get; set; } = null!;

    public ICollection<ActividadRequisito> ActividadRequisitos { get; set; } = new List<ActividadRequisito>();
}