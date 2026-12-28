using PoolActividades.Domain.Entities;

namespace PoolActividades.Domain.Evaluacion;

public interface IEvaluadorRequisito 
{
    bool PuedeEvaluar(Requisito requisito);

    ResultadoEvaluacion Evaluar(Funcionario funcionario, Requisito requisito, DateOnly fechaEvaluacion);
}