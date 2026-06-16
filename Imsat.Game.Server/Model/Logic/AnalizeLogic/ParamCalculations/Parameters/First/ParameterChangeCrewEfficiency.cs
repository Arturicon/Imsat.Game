using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Trains;
using System;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First
{
    class ParameterChangeCrewEfficiency : ICalculatedParameter
    {
        private readonly TrainCatalog _trainCatalog;

        public string Title => "Время локомотивной бригады от прибытия до сдачи ТПС";
        public string Measure => "мин.";
        public object Value { get; private set; }

        public ParameterType Type => ParameterType.ChangeCrewEfficiency;
        public ParameterGroup Group => ParameterGroup.Old;

        public ParameterChangeCrewEfficiency(TrainCatalog trainCatalog)
        {
            _trainCatalog = trainCatalog;
        }

        public void Calculate()
        {
            var sumTime = TimeSpan.Zero;
            foreach (var train in _trainCatalog.CorrectTrains.Select(x => x as P1Train))
            {
                sumTime += (TimeSpan)(train.ChangingCrew.EndTime - train.StartTime);
            }
            var time = sumTime != TimeSpan.Zero ? TimeSpan.FromMinutes(sumTime.TotalMinutes / _trainCatalog.CorrectTrains.Count()) : TimeSpan.Zero;
            Value = Math.Round(time.TotalMinutes, 2);
        }
    }
}
