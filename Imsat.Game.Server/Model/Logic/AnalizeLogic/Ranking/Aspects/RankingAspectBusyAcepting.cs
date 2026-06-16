using Imsat.Formats;
using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Trains;
using System.Collections.Generic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    class RankingAspectBusyAcepting : IRankingAspect
    {
        private readonly IEnumerable<ITrain> _trains;
        string IRankingAspect.Name => "Прием поезда на занятый путь (крушение)";
        public RankingAspectType Type => RankingAspectType.BusyAcepting;
        public double MaxScorePenalty { get; }

        public RankingAspectBusyAcepting(IEnumerable<ITrain> allTrains, double maxScorePenalty)
        {
            _trains = allTrains;
            MaxScorePenalty = maxScorePenalty;
        }
        double IRankingAspect.GetLostScore()
        {
            return _trains.Any(x => x.Mistakes.Any(m => m.MistakeType == MistakeType.BusyRailway)) ? MaxScorePenalty : 0;
        }
    }
}
