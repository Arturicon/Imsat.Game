using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First.New
{
    internal class ParameterCountDeparture_Reverse : ICalculatedParameter
    {
        private readonly TrainCatalog _trainReport;
        public ParameterType Type => ParameterType.ReverseCountDeparture;
        public string Title => "Количество не отправленных поездов";
        public object Value { get; private set; }
        public string Measure => "поезд";

        public ParameterGroup Group => ParameterGroup.New;

        public ParameterCountDeparture_Reverse(TrainCatalog trainReport)
        {
            _trainReport = trainReport;
        }

        public void Calculate()
        {
            Value = _trainReport.Trains.Count() - _trainReport.CorrectTrains.Where(x => x.Contains<DepartureOperation>()).Count();
        }
    }
}
