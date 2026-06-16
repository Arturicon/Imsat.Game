using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;


namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second
{
    class ParameterCountShunting : AbstractParamWayBusyness
    {
        public ParameterCountShunting(OperationCatalog operationCatalog, SchemeData settings) : base(operationCatalog, settings)
        {
            _railwayTrack = RailwayTrack.Shunting;
        }
        public override ParameterType Type => ParameterType.CountShunting;
        public override string Title => "Загрузка маневрового локомотива";
    }    
}
