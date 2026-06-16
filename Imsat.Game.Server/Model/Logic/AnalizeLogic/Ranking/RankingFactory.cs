using Imsat.Game.Model.AnalizeLogic.CheckMistakes;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.Ranking.Aspects;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using System;

namespace Imsat.Game.Model.AnalizeLogic.Ranking
{
    class RankingFactory
    {
        private readonly ParamReport _paramReport;
        private readonly SchemeData _schemeData;
        private readonly TrainCatalog _trainCatalog;
        private readonly MistakeReport _mistakeReport;
        private readonly OperationCatalog _operationCatalog;
        private readonly InitialData _initialData;

        public RankingFactory(ParamReport paramReport, StationSettings stationSettings, TrainCatalog trainCatalog, MistakeReport mistakeReport, OperationCatalog operationCatalog)
        {
            _paramReport = paramReport;
            _schemeData = stationSettings.SchemeData;
            _initialData = stationSettings.InitialData;
            _trainCatalog = trainCatalog;
            _mistakeReport = mistakeReport;
            _operationCatalog = operationCatalog;
        }

        public IRankingAspect GetRankingAspect(Type type, double[] args)
        {
            switch (type.Name)
            {
                case nameof(RankingAspectAcceptingTrains):
                    return Activator.CreateInstance(type, _paramReport, _operationCatalog, args[0], args[1]) as IRankingAspect;
                case nameof(RankingAspectBusyAcepting):
                    return Activator.CreateInstance(type, _trainCatalog.Trains, args[0]) as IRankingAspect;
                case nameof(RankingAspectCrewEfficiency):
                    return Activator.CreateInstance(type, _paramReport, args[0], args[1]) as IRankingAspect;
                case nameof(RankingAspectDepartureTrains):
                    return Activator.CreateInstance(type, _paramReport, _operationCatalog, args[0], args[1]) as IRankingAspect;
                case nameof(RankingAspectDepartureWithoutFixation):
                    return Activator.CreateInstance(type, _trainCatalog.Trains, args[0]) as IRankingAspect;
                case nameof(RankingAspectDowntime):
                    return Activator.CreateInstance(type, _paramReport, args[0], args[1]) as IRankingAspect;
                case nameof(RankingAspectLocoCrew):
                    return Activator.CreateInstance(type, _paramReport, args[0], args[1]) as IRankingAspect;
                case nameof(RankingAspectLocoUncopling):
                    return Activator.CreateInstance(type, _trainCatalog.Trains, args[0]) as IRankingAspect;
                case nameof(RankingAspectPTO):
                    return Activator.CreateInstance(type, _paramReport, args[0], args[1]) as IRankingAspect;                    
                case nameof(RankingAspectSignalist):
                    return Activator.CreateInstance(type, _paramReport, args[0], args[1]) as IRankingAspect;
                case nameof(RankingAspectStopping):
                    return Activator.CreateInstance(type, _mistakeReport, args[0]) as IRankingAspect;
                case nameof(RankingAspectUsedLocoCrew):
                    return Activator.CreateInstance(type, _paramReport, _schemeData, args[0], args[1]) as IRankingAspect;
                case nameof(RankingAspecctShuntingBusyness):
                    return Activator.CreateInstance(type, _paramReport, args[0], args[1]) as IRankingAspect;
                case nameof(RankingAspectAccepterBusyness):
                    return Activator.CreateInstance(type, _paramReport, args[0], args[1]) as IRankingAspect;
                case nameof(RankingAspectReceiverBusyness):
                    return Activator.CreateInstance(type, _paramReport, args[0], args[1]) as IRankingAspect;
                case nameof(RankingAspectSostTrainBusyness):
                    return Activator.CreateInstance(type, _paramReport, args[0], args[1]) as IRankingAspect;
                case nameof(RankingAspectDowntimeUsualTruck):
                    return Activator.CreateInstance(type, _paramReport, args[0], args[1]) as IRankingAspect;
                case nameof(RankingAspectDowntimeLocalTruck):
                    return Activator.CreateInstance(type, _paramReport, args[0], args[1]) as IRankingAspect;
                case nameof(RankingAspectLoadedPlan):
                    return Activator.CreateInstance(type, _operationCatalog, _initialData, args[0], args[1]) as IRankingAspect;
                case nameof(RankingAspectUnloadedPlan):
                    return Activator.CreateInstance(type, _operationCatalog, _initialData, args[0], args[1]) as IRankingAspect;
            }
            throw new Exception($"Unknown IRankingAspect type: {type.FullName}");
        }
    }
}
