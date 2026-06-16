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

namespace Imsat.Game.Model.AnalizeLogic.TrainBuilders
{
    class TrainBuilderPhaseOne : ITrainBuilder
    {
        private readonly List<Type> _serviceOperationsTypes = new List<Type>
        {
            typeof(ArrivalOperation), typeof(DepartureOperation), typeof(FixationOperation), typeof(FixationOperation),
            typeof(ReduceBrakeOperation), typeof(TechServiceOperation), typeof(SnowplowOperation), typeof(UncouplingOperation)
        };
        private readonly List<RailwayTrack> _railwayTracksForCheck = new List<RailwayTrack>
            {RailwayTrack.One, RailwayTrack.Two, RailwayTrack.Three, RailwayTrack.Four, RailwayTrack.Five, RailwayTrack.Six, RailwayTrack.Seven, RailwayTrack.Eight,
        RailwayTrack.Nine, RailwayTrack.Ten};


        public TrainCatalog GetTrainReport(OperationCatalog catalog, InitialData _, TrainPatternsCatalog trainPatternsCatalog)
        {
            var report = new TrainCatalog();
            foreach (RailwayTrack railway in _railwayTracksForCheck)
            {
                var trains = BuildTrains(catalog, railway);
                CheckTrainsPatternMatching(trains, new TrainCorrectnesCheckerFirstPhase(trainPatternsCatalog));
                AddLocoServiceForTrains(catalog, trains);
                AddLocomotiveCrewToTrains(catalog, railway, trains);
                AddChangingCrew(catalog, railway, trains);
                FillReportWithTrains(report, trains);
            }
            return report;
        }

        private void CheckTrainsPatternMatching(IEnumerable<P1Train> trains, ITrainCorrectnessChecker trainPatterns)
        {
            foreach (var train in trains)
                train.CheckPatternMatching(trainPatterns);
        }

        private void FillReportWithTrains(TrainCatalog report, IEnumerable<P1Train> trains)
        {
            foreach (var train in trains)
            {
                report.Trains.Add(train);
            }
        }

        private IEnumerable<P1Train> BuildTrains(OperationCatalog catalog, RailwayTrack railwayTrack)
        {
            var trains = new List<P1Train>();
            var railwayOperations = catalog
                .GetOperations<IOperation>()
                .Where(x => x.RailwayTrack == railwayTrack)
                .OrderBy(x => x.StartTime)
                .ToList();

            P1Train train = null;

            for (var i = 0; i < railwayOperations.Count(); i++)
            {
                if (railwayOperations[i] is ArrivalOperation)
                {
                    if (train != null)
                        trains.Add(train);
                    train = new P1Train();
                }
                if (train != null && _serviceOperationsTypes.Contains(railwayOperations[i].GetType()))
                {
                    train.AddOperation(railwayOperations[i]);
                }
                if (railwayOperations[i] is DepartureOperation)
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

        private void AddChangingCrew(OperationCatalog catalog, RailwayTrack railway, IEnumerable<P1Train> trains)
        {
            var crews = catalog.GetOperations<ChangingCrewOperation>().Where(x => x.RailwayTrack == railway);
            foreach (var train in trains)
            {
                var crew = crews.FirstOrDefault(x => train.StartTime <= x.StartTime && train.EndTime >= x.StartTime);
                if (crew != null)
                    train.ChangingCrew = crew;
            }
        }
        private void AddLocomotiveCrewToTrains(OperationCatalog catalog, RailwayTrack railway, IEnumerable<P1Train> trains)
        {
            var locomotiveCrewOperations = catalog.GetOperations<LocoCrewArrivalOperation>().Where(x => x.RailwayTrack == railway).ToList();
            foreach (var train in trains)
            {
                var locoCrew = locomotiveCrewOperations
                    .Select(x => new { Crew = x, Diff = train.Last().StartTime - x.StartTime })
                    .Where(x => x.Diff > TimeSpan.Zero)
                    .OrderBy(x => x.Diff)
                    .FirstOrDefault();

                if (locoCrew == null)
                    continue;

                train.LocomotiveCrew = locoCrew.Crew;
                locomotiveCrewOperations.Remove(locoCrew.Crew);
            }
        }
        private void AddLocoServiceForTrains(OperationCatalog catalog, IEnumerable<P1Train> trains)
        {
            var locoServices = catalog.GetOperations<LocomotiveTechServiceOperation>();

            foreach (var train in trains)
            {
                if (string.IsNullOrEmpty(train.Number))
                    continue;

                var locoService = locoServices.FirstOrDefault(x => x.TrainNumber == train.Number);
                if (locoService == null)
                    continue;

                train.LocomotiveTechService = locoService;
            }
        }
    }
}
