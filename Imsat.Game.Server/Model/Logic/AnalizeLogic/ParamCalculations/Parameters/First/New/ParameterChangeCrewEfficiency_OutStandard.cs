using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Trains;
using System;
using System.Linq;


namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First.New
{
    internal class ParameterChangeCrewEfficiency_OutStandard : ICalculatedParameter
    {
        private readonly TrainCatalog _trainCatalog;
        private readonly ParamStandardSettings _settings;

        public string Title => "Время превышения нормы времени от прибытия локомотивной бригады с поездом до сдачи ТПС";
        public string Measure => "мин.";
        public object Value { get; private set; }

        public ParameterType Type => ParameterType.OutChangeCrewEfficiency;
        public ParameterGroup Group => ParameterGroup.New;

        public ParameterChangeCrewEfficiency_OutStandard(TrainCatalog trainCatalog, ParamStandardSettings settings)
        {
            _trainCatalog = trainCatalog;
            _settings = settings;
        }

        public void Calculate()
        {
            var sumTime = TimeSpan.Zero;
            foreach (var train in _trainCatalog.CorrectTrains.Select(x => x as P1Train))
            {
                sumTime += (TimeSpan)(train.ChangingCrew.EndTime - train.StartTime);
            }
            var time = sumTime != TimeSpan.Zero ? TimeSpan.FromMinutes(sumTime.TotalMinutes / _trainCatalog.CorrectTrains.Count()) : TimeSpan.Zero;
            Value = Math.Round(time.TotalMinutes - _settings.CrewEfficiencyTPCStandard, 2);
        }
    }
}
