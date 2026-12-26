namespace PoolActividades.Domain.Entities;

public class Unidad
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activa { get; set; } = true;

    public ICollection<Funcionario> Funcionarios { get; set; } = new List<Funcionario>();
}