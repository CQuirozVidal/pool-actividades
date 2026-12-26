using PoolActividades.Domain.Enums;

namespace PoolActividades.Domain.Entities;

public class HistorialEstado
{
    public int Id { get; set; }
    public EstadoPostulacion? EstadoAnterior { get; set; }
    public EstadoPostulacion EstadoNuevo { get; set; }
    public string? Comentario { get; set; }
    public bool ContradiceEvaluacion { get; set; }  
    public DateTime Fecha { get; set; }

    public int PostulacionId { get; set; }
    public Postulacion Postulacion { get; set; } = null!;

    public int? FuncionarioId { get; set; }
    public Funcionario? Funcionario { get; set; }

}