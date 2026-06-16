using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;


namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First
{
    class ParameterRatioPTOBusyness : AbstractParamWayBusyness
    {
        public ParameterRatioPTOBusyness(OperationCatalog operationCatalog, SchemeData settings) : base(operationCatalog, settings)
        {
            _railwayTrack = RailwayTrack.PtoBrigade;
        }

        public override string Title => "Загрузка бригады ПТО (осмотрщик-ремонтник вагонов)";

        public override ParameterType Type => ParameterType.RatioPTOBusyness;
    }
}
