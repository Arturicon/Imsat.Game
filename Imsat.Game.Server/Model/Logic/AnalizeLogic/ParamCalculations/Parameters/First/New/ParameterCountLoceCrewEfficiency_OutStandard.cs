using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Trains;
using System;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First.New
{
    internal class ParameterCountLoceCrewEfficiency_OutStandard : ICalculatedParameter
    {
        private readonly TrainCatalog _trainReport;
        private readonly ParamStandardSettings _settings;

        public string Title => "Время превышения нормы времени от явки локомотивной бригады до отправления с поездом";
        public string Measure => "мин.";
        public ParameterType Type => ParameterType.OutCountLoceCrewEfficiency;
        public ParameterGroup Group => ParameterGroup.New;
        public object Value { get; private set; }
        public ParameterCountLoceCrewEfficiency_OutStandard(TrainCatalog trainReport, ParamStandardSettings settings)
        {
            _trainReport = trainReport;
            _settings = settings;
        }

        public void Calculate()
        {
            var sumTime = TimeSpan.Zero;
            foreach (var train in _trainReport.CorrectTrains.Select(x => x as P1Train))
            {
                sumTime += (TimeSpan)(train.EndTime - train.LocomotiveCrew.StartTime);
            }

            var time = sumTime != TimeSpan.Zero ? TimeSpan.FromMinutes(sumTime.TotalMinutes / _trainReport.CorrectTrains.Count()) : TimeSpan.Zero;
            Value = Math.Round(time.TotalMinutes - _settings.LoceCrewEfficiencyStandard, 2);
        }
    }
}
