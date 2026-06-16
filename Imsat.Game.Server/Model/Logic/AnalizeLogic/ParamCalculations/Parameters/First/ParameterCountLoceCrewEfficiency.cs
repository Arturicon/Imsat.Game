using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Trains;
using System;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First
{
    class ParameterCountLoceCrewEfficiency : ICalculatedParameter
    {
        private readonly TrainCatalog _trainReport;
        public string Title => "Время локомотивной бригады от явки до отправления с поездом";
        public string Measure => "мин.";
        public ParameterType Type => ParameterType.CountLoceCrewEfficiency;
        public ParameterGroup Group => ParameterGroup.Old;
        public object Value { get; private set; }
        public ParameterCountLoceCrewEfficiency(TrainCatalog trainReport)
        {
            _trainReport = trainReport;
        }

        public void Calculate()
        {
            var sumTime = TimeSpan.Zero;
            foreach (var train in _trainReport.CorrectTrains.Select(x => x as P1Train))
            {
                sumTime += (TimeSpan)(train.EndTime - train.LocomotiveCrew.StartTime);
            }

            var time = sumTime != TimeSpan.Zero ? TimeSpan.FromMinutes(sumTime.TotalMinutes / _trainReport.CorrectTrains.Count()) : TimeSpan.Zero;
            Value = Math.Round(time.TotalMinutes, 2);
        }
    }
}
