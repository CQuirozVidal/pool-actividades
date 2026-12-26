using PoolActividades.Domain.Enums;
using System.Globalization;

namespace PoolActividades.Domain.Entities;

public class  Requisito
{
    public int Id { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public TipoRequisito Tipo { get; set; }
    public OperadorRequisito Operador { get; set; }

    public int Valor { get; set; }

    public ICollection<ActividadRequisito> ActividadRequisitos { get; set; } = new List<ActividadRequisito>();
}