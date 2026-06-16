using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    class RankingAspectLoadedPlan : IRankingAspect
    {
        private readonly OperationCatalog _operationCatalog;
        private readonly InitialData _initialData;
        private readonly double _stepLost;

        public string Name => "Выполнение плана по погрузке";
        public RankingAspectType Type => RankingAspectType.LoadedPlan;
        public double MaxScorePenalty { get; }
        public RankingAspectLoadedPlan(OperationCatalog operationCatalog, InitialData initialData, double maxScorePenalty, double stepLost)
        {
            this._operationCatalog = operationCatalog;
            this._initialData = initialData;
            this._stepLost = stepLost;
            MaxScorePenalty = maxScorePenalty;
        }

        public double GetLostScore()
        {
            var plan = GetPlan(_initialData.ArrivalMarks);

            if (plan == 0)
                return 0;
            var fact = _operationCatalog.GetOperations<LoadingOperation>().Count();
            var notDone = (int)Math.Floor((1 - (double)fact / (double)plan) * 10);
            var value = notDone * _stepLost;
            return Math.Min(Math.Max(value, 0), MaxScorePenalty);
        }

        private int GetPlan(IEnumerable<AdjustTrainMark> arrivalMarks)
        {
            var tracksOne = arrivalMarks.Where(x => x.TrainType == TrainType.P2ShuntingTrain).Select(x => x.LoadingTrackOne);
            var tracksTwo = arrivalMarks.Where(x => x.TrainType == TrainType.P2ShuntingTrain).Select(x => x.LoadingTrackTwo);
            var plan = tracksOne.Concat(tracksTwo).Where(x => x == RailwayTrack.Factory_1 || x == RailwayTrack.Factory_4).Count();
            return plan;
        }
    }
}
