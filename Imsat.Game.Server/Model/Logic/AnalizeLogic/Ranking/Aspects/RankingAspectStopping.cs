using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.CheckMistakes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    class RankingAspectStopping : IRankingAspect
    {
        private readonly MistakeReport _mistakeReport;
        string IRankingAspect.Name => "Остановка поезда у входного сигнала";
        public RankingAspectType Type => RankingAspectType.Stopping;
        public double MaxScorePenalty { get; }

        public RankingAspectStopping(MistakeReport mistakeReport, double maxScorePenalty)
        {
            _mistakeReport = mistakeReport;
            MaxScorePenalty = maxScorePenalty;
        }
        double IRankingAspect.GetLostScore()
        {
            return _mistakeReport.OtherMistakes.Any(x => x.MistakeType == MistakeType.PlanUnperformed) ? MaxScorePenalty : 0;
        }
    }
}
