using Imsat.Game.DTO;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;


namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second
{
    class ParameterCountAccepterTrains : AbstractParamWayBusyness
    {
        public ParameterCountAccepterTrains(OperationCatalog operationCatalog, SchemeData settings) : base(operationCatalog, settings)
        {
            _railwayTrack= RailwayTrack.PkoBrigade;
        }
        public override ParameterType Type => ParameterType.CountAccepterTrains;
        public override string Title => "Загрузка приемщика поездов";
    }
}
