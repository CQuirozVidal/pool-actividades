using PoolActividades.Domain.Entities;
using PoolActividades.Domain.Enums;

namespace PoolActividades.Domain.Evaluacion;

public class EvaluadorUnidad : IEvaluadorRequisito
{
    public bool PuedeEvaluar(Requisito requisito)
    {
        return requisito.Tipo == TipoRequisito.Unidad;
    }

    public ResultadoEvaluacion Evaluar(Funcionario funcionario, Requisito requisito, DateOnly fechaEvaluacion)
    {
        var unidadDelFuncionario = funcionario.UnidadId;
        var unidadDelRequisito = requisito.Valor;

        bool cumple;
        string motivo;

        if (requisito.Operador == OperadorRequisito.Pertenece)
        {
            cumple = unidadDelFuncionario == unidadDelRequisito;
            motivo = cumple ? $"Cumple: pertenece a la unidad {unidadDelFuncionario}, que es la exigida.": $"No cumple: pertenece a la unidad {unidadDelFuncionario} y se exige la unidad {unidadDelRequisito}.";
        }
        else if (requisito.Operador == OperadorRequisito.NoPertenece)
        {
            cumple = unidadDelFuncionario != unidadDelRequisito;
            motivo = cumple ? $"Cumple: pertenece a la unidad {unidadDelFuncionario}, distinta de la unidad excluida {unidadDelRequisito}." : $"No cumple: pertenece a la unidad {unidadDelRequisito}, que está excluida.";
        }
        else
        {
            throw new InvalidOperationException(
                $"La unidad solo se puede evaluar con los operadores {OperadorRequisito.Pertenece} o {OperadorRequisito.NoPertenece}.");
        }

        return new ResultadoEvaluacion(unidadDelFuncionario, cumple, motivo);
    }
}