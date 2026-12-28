using PoolActividades.Domain.Entities;
using PoolActividades.Domain.Enums;

namespace PoolActividades.Domain.Evaluacion;

public class EvaluadorAntiguedad : IEvaluadorRequisito
{
    public bool PuedeEvaluar(Requisito requisito)
    {
        return requisito.Tipo == TipoRequisito.Antiguedad;
    }

    public ResultadoEvaluacion Evaluar(Funcionario funcionario, Requisito requisito, DateOnly fechaEvaluacion)
    {
        if (requisito.Operador != OperadorRequisito.MayorOIgual) 
        {
            throw new InvalidOperationException
            (
                $"La antigüedad solo se puede evaluar con el operador {OperadorRequisito.MayorOIgual}."
            );
        }

        var anios = CalcularAnios(funcionario.FechaIngreso, fechaEvaluacion);
        var cumple = anios >= requisito.Valor;

        var motivo = cumple ? $"Cumple: tiene {anios} años de antigüedad y se exige al menos {requisito.Valor}." : $"No cumple: tiene {anios} años de antigüedad y se exige al menos {requisito.Valor}.";

        return new ResultadoEvaluacion(anios, cumple, motivo);
    }

    private static int CalcularAnios(DateOnly ingreso, DateOnly fecha) 
    {
        var anios = fecha.Year - ingreso.Year;

        if (fecha < ingreso.AddYears(anios)) 
        {
            anios--;
        }

        return Math.Max(anios, 0);
    }  
}
