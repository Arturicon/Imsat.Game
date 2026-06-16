using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns;
using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns.Checkers;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Entities.Trains;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;

namespace Imsat.Game.Model.AnalizeLogic.TrainBuilders
{
    class TrainBuilderPhaseTwo : ITrainBuilder
    {
        readonly IEnumerable<RailwayTrack> _railwayTracksForCheck = new List<RailwayTrack>
            {RailwayTrack.One, RailwayTrack.Two, RailwayTrack.Three, RailwayTrack.Four, RailwayTrack.Five, RailwayTrack.Six, RailwayTrack.Seven, RailwayTrack.Eight,
        RailwayTrack.Nine, RailwayTrack.Ten};

        private ITrainCorrectnessChecker _trainPatterns;
        private readonly List<IOperation> _usedInTrainOperations = new List<IOperation>();

        public TrainCatalog GetTrainReport(OperationCatalog catalog, InitialData initialData, TrainPatternsCatalog trainPatternsCatalog)
        {
            _trainPatterns = new TrainCorrectnesCheckerSecondPhase(initialData, trainPatternsCatalog);
            var trainCatalog = new TrainCatalog();
            foreach (RailwayTrack railway in _railwayTracksForCheck)
            {
                var trains = BuildTrains(catalog, railway);
                CheckTrainsPatternMatching(trains);
                trainCatalog.Trains.AddRange(trains);
            }
            trainCatalog.ShuntingLinks = CollectShuntingLinks(catalog);
            return trainCatalog;
        }

        private List<Tuple<string, string>> CollectShuntingLinks(OperationCatalog catalog)
        {
            var links = new List<Tuple<string, string>>();
            var railways = new List<RailwayTrack> { RailwayTrack.Factory_1, RailwayTrack.Factory_2, RailwayTrack.Factory_3, RailwayTrack.Factory_4 };
            foreach (var railway in railways)
            {
                var shuntings = catalog.GetOperations<ShuntingWorkOperation>().Where(x => x.RailwayTrack == railway).ToArray();
                if (shuntings.Count() < 2)
                    continue;
                var count = Math.Floor((double)(shuntings.Count() / 2));
                for (var i = 0; i < count + 1; i += 2)
                {
                    links.Add(new Tuple<string, string>(shuntings[i].TrainNumber, shuntings[i + 1].TrainNumber));
                }
            }
            return links;
        }
        private void CheckTrainsPatternMatching(IEnumerable<ITrain> trains)
        {
            foreach (var train in trains)
                train.CheckPatternMatching(_trainPatterns);
        }
        private IEnumerable<ITrain> BuildTrains(OperationCatalog catalog, RailwayTrack railwayTrack)
        {
            var trains = new List<ITrain>();
            var railwayOperations = GetTrackOperations(catalog, railwayTrack).ToList();
            var maxAmountShuntingsInTrain = 4;
            ITrain train = null;
            for (var i = 0; i < railwayOperations.Count(); i++)
            {
                if (_usedInTrainOperations.Contains(railwayOperations[i]))
                    continue;       
                if (railwayOperations[i] is ArrivalOperation)
                {
                    if (train != null)
                        trains.Add(train);
                    train = new P2Train();
                }
                if (train != null)
                {
                    train.AddOperation(railwayOperations[i]);
                    _usedInTrainOperations.Add(railwayOperations[i]);
                }
                if (railwayOperations[i] is ShuntingWorkOperation)
                {
                    IEnumerable<IOperation> zavodOperations;                  
                    if (train != null && train.Contains<ArrivalOperation>())
                    {
                        zavodOperations = GetOperationFromZavodWayToFinishTrain((ShuntingWorkOperation)railwayOperations[i], catalog);
                    }                      
                    else
                    {
                        if (train == null)
                        {
                            train = new P2Train();
                            train.AddOperation(railwayOperations[i]);
                        }
                        zavodOperations = GetOperationFromZavodWayToStartTrain((ShuntingWorkOperation)railwayOperations[i], catalog);
                    }
                    train.AddOperations(zavodOperations);
                    _usedInTrainOperations.AddRange(zavodOperations);
                }

                var signOfTrainEnd1 = railwayOperations[i] is DepartureOperation;
                var signOfTrainEnd2 = train!=null && train.Contains<ArrivalOperation>() && train.GetOperations<ShuntingWorkOperation>().Count()>= maxAmountShuntingsInTrain;
                if (signOfTrainEnd1 || signOfTrainEnd2)
                {
                    if (train != null)
                        trains.Add(train);
                    train = null;
                }

            }
            if (train != null)
                trains.Add(train);

            return trains;
        }

        private IEnumerable<IOperation> GetOperationFromZavodWayToFinishTrain(ShuntingWorkOperation shuntingWork, OperationCatalog operationCatalog)
        {
            var list = new List<IOperation>();
            var connectedShunting = GetConnectShunting(shuntingWork, operationCatalog);

            if (connectedShunting == null)
                return list;

            var zavodOperations = GetTrackOperations(operationCatalog, connectedShunting.RailwayTrack);
            var startIndex = zavodOperations.IndexOf(connectedShunting);
            for (var i = startIndex; i < Math.Min(startIndex + 4, zavodOperations.Count); i++)
            {
                if (zavodOperations[i] is AcceptanceAndDeliveryOperation)
                    break;

                list.Add(zavodOperations[i]);
            }

            return list;
        }


        private IEnumerable<IOperation> GetOperationFromZavodWayToStartTrain(ShuntingWorkOperation shuntingWork, OperationCatalog operationCatalog)
        {
            var list = new List<IOperation>();
            var connectedShunting = GetConnectShunting(shuntingWork, operationCatalog);

            if (connectedShunting == null)
                return list;

            var zavodOperations = GetTrackOperations(operationCatalog, connectedShunting.RailwayTrack);
            var startIndex = zavodOperations.IndexOf(connectedShunting);

            var startDepartureTrain = false;
            for (var i = Math.Max(startIndex - 5, 0); i <= startIndex; i++)
            {
                var operation = zavodOperations[i];
                if (operation is AcceptanceAndDeliveryOperation || operation is TechServiceOperation)
                    startDepartureTrain = true;

                if (startDepartureTrain)
                    list.Add(operation);

                if (operation is LoadingOperation || operation is UnloadingOperation)
                    startDepartureTrain = true;
            }

            return list;
        }
        private ShuntingWorkOperation GetConnectShunting(ShuntingWorkOperation shuntingWork, OperationCatalog operationCatalog)
        {
            var connectedShuntingVariants = operationCatalog.GetOperations<ShuntingWorkOperation>()
                            .Where(x => x.TrainNumber == shuntingWork.TrainNumber)
                            .Where(x => !_railwayTracksForCheck.Contains(x.RailwayTrack));

            var connectedShunting = connectedShuntingVariants
                .OrderBy(x => Math.Abs(((TimeSpan)(x.StartTime - shuntingWork.StartTime)).TotalMinutes))
                .FirstOrDefault();
            return connectedShunting;
        }
        private List<IOperation> GetTrackOperations(OperationCatalog catalog, RailwayTrack railwayTrack)
        {
            return catalog.GetOperations<IOperation>()
                .Where(x => x.RailwayTrack == railwayTrack)
                .OrderBy(x => x.StartTime)
                .ToList();
        }
    }
}
