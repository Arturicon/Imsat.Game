using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Trains;
using System.Collections.Generic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    class RankingAspectLocoUncopling : IRankingAspect
    {
        private readonly IEnumerable<ITrain> _trains;
        string IRankingAspect.Name => "Отцепка локомотива без закрепления поезда (уход подвижного состава)";
        public RankingAspectType Type => RankingAspectType.LocoUncopling;
        public double MaxScorePenalty { get; }

        public RankingAspectLocoUncopling(IEnumerable<ITrain> allTrains, double maxScorePenalty)
        {
            _trains = allTrains;
            MaxScorePenalty = maxScorePenalty;
        }

        double IRankingAspect.GetLostScore()
        {
            return _trains.Any(x => x.Mistakes.Any(m => m.MistakeType == MistakeType.UncouplingWithoutAnchors)) ? MaxScorePenalty : 0;
        }
    }
}
