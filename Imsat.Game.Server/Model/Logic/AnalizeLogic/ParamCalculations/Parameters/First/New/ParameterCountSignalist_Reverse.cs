using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;


namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First.New
{
    internal class ParameterCountSignalist_Reverse : AbstractParamWayBusyness_Reverse
    {
        public ParameterCountSignalist_Reverse(OperationCatalog operationCatalog, SchemeData settings) : base(operationCatalog, settings)
        {
            _railwayTrack = RailwayTrack.Signalist;
        }

        public override string Title => "Не выполнение загрузки сигналиста";
        public override ParameterType Type => ParameterType.ReverseCountSignalist;
    }
}
