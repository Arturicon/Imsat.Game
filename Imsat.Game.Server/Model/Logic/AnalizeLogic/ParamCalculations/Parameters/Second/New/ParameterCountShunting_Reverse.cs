using Imsat.Game.DTO;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second.New
{
    internal class ParameterCountShunting_Reverse : AbstractParamWayBusyness_Reverse
    {
        public ParameterCountShunting_Reverse(OperationCatalog operationCatalog, SchemeData settings) : base(operationCatalog, settings)
        {
            _railwayTrack = RailwayTrack.Shunting;
        }
        public override ParameterType Type => ParameterType.ReverseCountShunting;
        public override string Title => "Не выполнение загрузки маневрового локомотива";
    }
}
