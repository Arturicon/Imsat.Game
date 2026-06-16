using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters
{
    public interface ICalculatedParameter
    {
        string Title { get; }
        string Measure { get; }
        object Value { get; }
        ParameterType Type { get; }
        ParameterGroup Group { get; }
        void Calculate();
    }
}
