using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using System;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second
{
    class ParameterDowntimeOfUsualTrains : ICalculatedParameter
    {
        private readonly TrainCatalog trainCatalog;
        public ParameterType Type => ParameterType.DowntimeOfUsualTrains;
        public ParameterGroup Group => ParameterGroup.Old;
        public string Title => "Простой транзитного вагона без переработки";
        public string Measure => "мин.";
        public object Value { get; private set; }
        public ParameterDowntimeOfUsualTrains(TrainCatalog trainCatalog)
        {
            this.trainCatalog = trainCatalog;
        }

        public void Calculate()
        {
            var trains = trainCatalog.CorrectTrains.Where(x => x.TrainType == TrainType.UsualTrain);
            TimeSpan sumTime = TimeSpan.Zero;
            foreach (var train in trains)
            {
                sumTime += (TimeSpan)(train.EndTime - train.StartTime);
            }
            Value = Math.Round(sumTime.TotalMinutes / trains.Count(), 2);
        }
    }
}
