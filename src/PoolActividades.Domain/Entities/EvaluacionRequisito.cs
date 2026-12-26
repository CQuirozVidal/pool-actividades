namespace PoolActividades.Domain.Entities;

public class EvaluacionRequisito
{
    public int Id { get; set; }
    public int ValorObservado { get; set; }
    public bool Cumple { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public DateTime FechaEvaluacion { get; set; }

    public int PostulacionId { get; set; }  
    public Postulacion Postulacion { get; set; } = null!;

    public int RequisitoId { get; set; }
    public Requisito Requisito { get; set; } = null!;
}