using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;


namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second.New
{
    internal class ParametersCountSostPoezdov_Reverse : AbstractParamWayBusyness_Reverse
    {
        public ParametersCountSostPoezdov_Reverse(OperationCatalog operationCatalog, SchemeData settings) : base(operationCatalog, settings)
        {
            _railwayTrack = RailwayTrack.SostPoezdov;
        }

        public override string Title => "Не выполнение загрузки составителя";
        public override ParameterType Type => ParameterType.ReverseCountSostPoezdov;
    }
}
