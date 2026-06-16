using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First.New
{
    internal class ParameterCountNotArriving : ICalculatedParameter
    {
        private readonly TrainCatalog _trainReport;
        private readonly OperationCatalog _operationCatalog;

        public ParameterType Type => ParameterType.CountNotArriving;
        public string Title => "Количество поездов не принятых на станцию";
        public string Measure => "поезд";
        public object Value { get; private set; }

        public ParameterGroup Group => ParameterGroup.New;

        public ParameterCountNotArriving(TrainCatalog trainReport, OperationCatalog operationCatalog)
        {
            _trainReport = trainReport;
            _operationCatalog = operationCatalog;
        }

        public void Calculate()
        {
            int arrivingPlan = _operationCatalog.GetOperations<TrainMarkOperation>().Where(x => x.IsArrival).Count(); //28;
            Value = arrivingPlan - _trainReport.Trains.Where(x => x.Contains<ArrivalOperation>()).Count();
        }
    }
}
