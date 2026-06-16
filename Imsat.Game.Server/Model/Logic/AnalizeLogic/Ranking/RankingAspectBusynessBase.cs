using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using System;

namespace Imsat.Game.Model.AnalizeLogic.Ranking
{
    abstract class RankingAspectBusynessBase : IRankingAspect
    {
        public abstract string Name { get; }
        public double MaxScorePenalty { get; }
        public abstract RankingAspectType Type { get; }

        protected Type _busynessType;
        private readonly ParamReport _paramReport;
        private readonly double _stepLost;

        public RankingAspectBusynessBase(ParamReport paramReport, double maxScorePenalty, double stepLost)
        {
            _paramReport = paramReport;
            _stepLost = stepLost;
            MaxScorePenalty = maxScorePenalty;
        }

        double IRankingAspect.GetLostScore()
        {
            var signalistBusyness = _paramReport.GetCalculatedParameter(_busynessType).Value;
            int value = (int)Math.Floor((100 - (double)signalistBusyness) / 5);
            return Math.Min(_stepLost * value, MaxScorePenalty);
        }
    }
}
