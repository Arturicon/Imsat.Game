using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using System;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First
{
    class ParameterCountSignalist : AbstractParamWayBusyness
    {
        public ParameterCountSignalist(OperationCatalog operationCatalog, SchemeData settings) : base(operationCatalog, settings)
        {
            _railwayTrack = RailwayTrack.Signalist;
        }

        public override string Title => "Загрузка сигналиста";

        public override ParameterType Type => ParameterType.CountSignalist;
    }
}
