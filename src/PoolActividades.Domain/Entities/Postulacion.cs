using PoolActividades.Domain.Enums;

namespace PoolActividades.Domain.Entities;

public class Postulacion
{
    public int Id { get; set; }
    public EstadoPostulacion Estado { get; set; } = EstadoPostulacion.Borrador;
    public DateTime FechaCreacion { get; set; } 
    public DateTime? FechaEnvio { get; set; }

    public int FuncionarioId { get; set; }
    public Funcionario Funcionario { get; set; } = null!;

    public int ActividadId { get; set; }
    public Actividad Actividad { get; set; } = null!;


    public ICollection<EvaluacionRequisito> Evaluaciones { get; set; } = new List<EvaluacionRequisito>();

    public ICollection<HistorialEstado> Historial { get; set; } = new List<HistorialEstado>();
}