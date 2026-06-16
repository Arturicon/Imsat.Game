using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities;
using System;
using System.Linq;


namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First.New
{
    internal class ParameterCountDowntime_OutStandard : ICalculatedParameter
    {
        private readonly TrainCatalog _trainReport;
        private readonly ParamStandardSettings _settings;


        public ParameterType Type => ParameterType.OutCountDowntime;
        public string Title => "Превышение нормы среднего простоя поезда на станции";
        public string Measure => "мин.";
        public object Value { get; private set; }

        public ParameterGroup Group => ParameterGroup.New;

        public ParameterCountDowntime_OutStandard(TrainCatalog trainReport, ParamStandardSettings settings)
        {
            _trainReport = trainReport;
            _settings = settings;
        }

        public void Calculate()
        {
            var sumTime = TimeSpan.Zero;
            foreach (var train in _trainReport.CorrectTrains)
            {
                sumTime += (TimeSpan)(train.EndTime - train.StartTime);
            }
            var time = sumTime != TimeSpan.Zero ? TimeSpan.FromMinutes(sumTime.TotalMinutes / _trainReport.CorrectTrains.Count()) : TimeSpan.Zero;
            var outStandard = time - TimeSpan.FromMinutes(_settings.DowntimeStandard);
            Value = Math.Round(outStandard.TotalMinutes, 2);
        }
    }
}
