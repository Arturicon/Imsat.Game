using Imsat.Game.DTO;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second.New
{
    internal class ParameterCountAccepterTrains_Reverse : AbstractParamWayBusyness_Reverse
    {
        public ParameterCountAccepterTrains_Reverse(OperationCatalog operationCatalog, SchemeData settings) : base(operationCatalog, settings)
        {
            _railwayTrack = RailwayTrack.PkoBrigade;
        }
        public override ParameterType Type => ParameterType.ReverseCountAccepterTrains;
        public override string Title => "Не выполнение загрузки приемщика поездов";
    }
}
