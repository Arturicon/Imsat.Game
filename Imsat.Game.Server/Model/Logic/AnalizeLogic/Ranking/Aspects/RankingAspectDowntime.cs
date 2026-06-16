using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First;
using System;

namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    class RankingAspectDowntime : IRankingAspect
    {
        private readonly ParamReport _paramReport;
        private readonly double _stepLost;

        string IRankingAspect.Name => "Простой поезда на станции";
        public RankingAspectType Type => RankingAspectType.Downtime;
        public double MaxScorePenalty { get; }

        private readonly int _maxDowntime = 300;
        public RankingAspectDowntime(ParamReport paramReport, double maxScorePenalty, double stepLost)
        {
            _paramReport = paramReport;
            MaxScorePenalty = maxScorePenalty;
            this._stepLost = stepLost;
        }
        double IRankingAspect.GetLostScore()
        {
            var downtime = _paramReport.GetCalculatedParameter(typeof(ParameterCountDowntime)).Value;
            if ((double)downtime > _maxDowntime)
            {
                return MaxScorePenalty;
            }
            var value =(int)Math.Floor((double)downtime / 10d) * _stepLost;
            return Math.Min(value, MaxScorePenalty);
        }
    }
}
