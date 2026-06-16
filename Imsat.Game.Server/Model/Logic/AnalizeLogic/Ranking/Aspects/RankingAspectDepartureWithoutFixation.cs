using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Trains;
using System.Collections.Generic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    class RankingAspectDepartureWithoutFixation : IRankingAspect
    {
        private readonly IEnumerable<ITrain> _trains;
        string IRankingAspect.Name => "Отправления поезда без снятия закрепления";
        public RankingAspectType Type => RankingAspectType.DepartureWithoutFixation;
        public double MaxScorePenalty { get; }

        public RankingAspectDepartureWithoutFixation(IEnumerable<ITrain> allTrains, double maxScorePenalty)
        {
            _trains = allTrains;
            MaxScorePenalty = maxScorePenalty;
        }
        double IRankingAspect.GetLostScore()
        {
            return _trains.Any(x => x.Mistakes.Any(m => m.MistakeType == MistakeType.DepartureWithoutAnchors)) ? MaxScorePenalty : 0;
        }
    }
}
