using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using Microsoft.Office.Interop.Excel;
using System;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second
{
    class ParametersCountSostPoezdov : AbstractParamWayBusyness
    {
        public ParametersCountSostPoezdov(OperationCatalog operationCatalog, SchemeData settings) : base(operationCatalog, settings)
        {
            _railwayTrack = RailwayTrack.SostPoezdov;
        }

        public override string Title => "Загрузка составителя";

        public override ParameterType Type => ParameterType.CountSostPoezdov;
    }
}
