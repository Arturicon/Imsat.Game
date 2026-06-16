using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities;
using System;
using System.Linq;
using System.Runtime;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second.New
{
    internal class ParameterDowntimeOfUsualTrains_OutStandard : ICalculatedParameter
    {
        private readonly TrainCatalog _trainCatalog;
        private readonly ParamStandardSettings _settings;


        public ParameterType Type => ParameterType.OutDowntimeOfUsualTrains;
        public ParameterGroup Group => ParameterGroup.New;
        public string Title => "Превышение нормы среднего простоя транзитного вагона без переработки";
        public string Measure => "мин.";
        public object Value { get; private set; }
        public ParameterDowntimeOfUsualTrains_OutStandard(TrainCatalog trainCatalog, ParamStandardSettings settings)
        {
            _trainCatalog = trainCatalog;
            _settings = settings;
        }

        public void Calculate()
        {
            var trains = _trainCatalog.CorrectTrains.Where(x => x.TrainType == TrainType.UsualTrain);
            TimeSpan sumTime = TimeSpan.Zero;
            foreach (var train in trains)
            {
                sumTime += (TimeSpan)(train.EndTime - train.StartTime);
            }
            var outStandard = sumTime.TotalMinutes / trains.Count() - _settings.DowntimeOfUsualTrainsStandard;
            Value = Math.Round(outStandard, 2);
        }
    }
}
