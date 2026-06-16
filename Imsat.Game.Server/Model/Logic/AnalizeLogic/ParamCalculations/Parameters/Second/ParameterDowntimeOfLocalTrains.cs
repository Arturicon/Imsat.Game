using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second
{
    internal class ParameterDowntimeOfLocalTrains : ICalculatedParameter
    {
        private readonly TrainCatalog _trainCatalog;

        public string Title => "Простой местного вагона";
        public string Measure => "мин.";
        public object Value { get; private set; }

        public ParameterType Type => ParameterType.DowntimeOfLocalTrains;
        public ParameterGroup Group => ParameterGroup.Old;

        public ParameterDowntimeOfLocalTrains(TrainCatalog trainCatalog)
        {
            this._trainCatalog = trainCatalog;
        }


        public void Calculate()
        {
            var localTrains = _trainCatalog.CorrectTrains
                .Where(x => x.TrainType == TrainType.P2ShuntingTrain);

            TimeSpan sumTime = TimeSpan.Zero;
            int count = 0;

            foreach (var link in _trainCatalog.ShuntingLinks)
            {
                var train1 = localTrains.FirstOrDefault(train => train.OfType<ShuntingWorkOperation>().Any(x => x.TrainNumber == link.Item1));
                var train2 = localTrains.FirstOrDefault(train => train.OfType<ShuntingWorkOperation>().Any(x => x.TrainNumber == link.Item2));

                if (train1 != null && train2 != null)
                {
                    var arrivalTrain = train1.StartTime < train2.StartTime ? train1 : train2;
                    var departureTrain = arrivalTrain == train1 ? train2 : train1;

                    sumTime += (TimeSpan)(departureTrain.EndTime - arrivalTrain.StartTime);
                    count++;
                }
            }
            Value = Math.Round((sumTime.TotalMinutes / count), 2);
        }
    }
}
