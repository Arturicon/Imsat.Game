using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Extensions;
using System.Collections.Generic;
using System;
using System.Linq;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    class MistakeCheckerBusyAcception : IMistakeChecker
    {
        private readonly TrainCatalog _trainCatalog;

        public string MistakeMessage => MistakeType.GetDescription(); //"Прием поезда на занятый путь";
        public MistakeType MistakeType => MistakeType.BusyRailway;
        public MistakeGroup MistakeGroup => MistakeGroup.Structural;

        public MistakeCheckerBusyAcception(TrainCatalog trainCatalog)
        {
            this._trainCatalog = trainCatalog;
        }
        public void CheckMistakes()
        {
            foreach (RailwayTrack railway in Enum.GetValues(typeof(RailwayTrack)))
            {
                var trains = _trainCatalog.Trains.Where(x => x.RailwayTrack == railway);
                var incompletedTrains = trains.Where(x => !x.Contains<DepartureOperation>() && !x.Contains<ShuntingWorkOperation>());
                var timeBeginLastTrain = trains.Select(x => x.StartTime).Max();
                foreach (var incompletedTrain in incompletedTrains)
                {
                    if (incompletedTrain.StartTime < timeBeginLastTrain)
                    {
                        incompletedTrain.AddMistake(new Mistake(MistakeMessage, $"Поезд №{incompletedTrain.Number}", MistakeType, incompletedTrain.GetIds(), MistakeGroup));
                    }
                }
            }

            var trainsWithSnowMachine = _trainCatalog.Trains.Where(x => x.Contains<SnowplowOperation>());
            foreach (var train in trainsWithSnowMachine)
            {
                if (!train.Mistakes.Any(x => x.MistakeType == MistakeType.BusyRailway))
                    train.AddMistake(new Mistake(MistakeMessage, $"", MistakeType, train.GetIds(), MistakeGroup));
            }
        }
    }
}
