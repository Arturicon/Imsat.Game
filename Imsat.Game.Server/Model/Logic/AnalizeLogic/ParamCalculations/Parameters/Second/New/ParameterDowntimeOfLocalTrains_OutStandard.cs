using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second.New
{
    internal class ParameterDowntimeOfLocalTrains_OutStandard : ICalculatedParameter
    {
        private readonly TrainCatalog _trainCatalog;
        private readonly ParamStandardSettings _settings;


        public string Title => "Превышение нормы среднего простоя местного вагона";
        public string Measure => "мин.";
        public object Value { get; private set; }

        public ParameterType Type => ParameterType.OutDowntimeOfLocalTrains;
        public ParameterGroup Group => ParameterGroup.New;

        public ParameterDowntimeOfLocalTrains_OutStandard(TrainCatalog trainCatalog, ParamStandardSettings settings)
        {
            _trainCatalog = trainCatalog;
            _settings = settings;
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
            Value = Math.Round(sumTime.TotalMinutes / count - _settings.DowntimeOfLocalTrainsStandard, 2);
        }
    }
}
