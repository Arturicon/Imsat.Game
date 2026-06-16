using Imsat.Game.DTO;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using System;
using System.Collections.Generic;
using System.Text;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second.New
{
    internal class ParametersCountReceiver_Reverse : AbstractParamWayBusyness_Reverse
    {
        public ParametersCountReceiver_Reverse(OperationCatalog operationCatalog, SchemeData settings) : base(operationCatalog, settings)
        {
            _railwayTrack = RailwayTrack.Receiver;
        }

        public override string Title => "Не выполнение загрузки приемосдатчика";
        public override ParameterType Type => ParameterType.ReverseCountReceiver;
    }
}
