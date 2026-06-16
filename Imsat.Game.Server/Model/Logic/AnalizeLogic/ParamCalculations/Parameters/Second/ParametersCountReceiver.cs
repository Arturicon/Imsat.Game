using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second
{
    class ParametersCountReceiver : AbstractParamWayBusyness
    {
        public ParametersCountReceiver(OperationCatalog operationCatalog, SchemeData settings) : base(operationCatalog, settings)
        {
            _railwayTrack = RailwayTrack.Receiver;
        }

        public override string Title => "Загрузка приемосдатчика";

        public override ParameterType Type => ParameterType.CountReceiver;
    }
}
