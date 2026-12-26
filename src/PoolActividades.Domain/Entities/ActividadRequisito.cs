namespace PoolActividades.Domain.Entities;

public class ActividadRequisito
{
    public int ActividadId { get; set; }
    public Actividad Actividad { get; set; } = null!;

    public int RequisitoId { get; set; }
    public Requisito Requisito { get; set; } = null!;
}