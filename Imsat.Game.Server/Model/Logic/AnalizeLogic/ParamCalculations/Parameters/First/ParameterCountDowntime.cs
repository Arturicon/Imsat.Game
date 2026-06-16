using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities;
using System;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First
{
    class ParameterCountDowntime : ICalculatedParameter
    {
        private readonly TrainCatalog _trainReport;
        public ParameterType Type => ParameterType.CountDowntime;
        public string Title => "Простой поезда на станции";
        public string Measure => "мин.";
        public object Value { get; private set; }

        public ParameterGroup Group => ParameterGroup.Old;

        public ParameterCountDowntime(TrainCatalog trainReport)
        {
            _trainReport = trainReport;
        }

        public void Calculate()
        {
            var sumTime = TimeSpan.Zero;
            foreach (var train in _trainReport.CorrectTrains)
            {
                sumTime += (TimeSpan)(train.EndTime - train.StartTime);
            }
            var time = sumTime != TimeSpan.Zero ? TimeSpan.FromMinutes(sumTime.TotalMinutes / _trainReport.CorrectTrains.Count()) : TimeSpan.Zero;
            Value = Math.Round(time.TotalMinutes, 2);
        }
    }
}
