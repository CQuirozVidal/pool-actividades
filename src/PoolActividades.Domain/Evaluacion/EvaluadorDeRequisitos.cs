using PoolActividades.Domain.Entities;

namespace PoolActividades.Domain.Evaluacion;

public class EvaluadorDeRequisitos 
{
    private readonly IEnumerable<IEvaluadorRequisito> _evaluadores;

    public EvaluadorDeRequisitos(IEnumerable<IEvaluadorRequisito> evaluadores)
    {
        _evaluadores = evaluadores;
    }

    public ResultadoEvaluacion Evaluar(Funcionario funcionario, Requisito requisito, DateOnly fechaEvaluacion) 
    {
        var evaluador = _evaluadores.FirstOrDefault(e => e.PuedeEvaluar(requisito));

        if (evaluador is null) 
        {
            throw new InvalidOperationException
                (
                    $"No hay un evaluador para los requisitos de tipo {requisito.Tipo}."
                );
        }

        return evaluador.Evaluar(funcionario, requisito, fechaEvaluacion);
    }
}