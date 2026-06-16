using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First.New
{
    internal class ParameterRatioPTOBusyness_Reverse : AbstractParamWayBusyness_Reverse
    {
        public ParameterRatioPTOBusyness_Reverse(OperationCatalog operationCatalog, SchemeData settings) : base(operationCatalog, settings)
        {
            _railwayTrack = RailwayTrack.PtoBrigade;
        }

        public override string Title => "Не выполнение загрузки ПТО";
        public override ParameterType Type => ParameterType.ReverseRatioPTOBusyness;
    }
}
