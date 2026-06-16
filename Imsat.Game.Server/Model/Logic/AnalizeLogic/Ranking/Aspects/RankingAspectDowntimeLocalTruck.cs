using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second;
using System;

namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    internal class RankingAspectDowntimeLocalTruck : IRankingAspect
    {
        private readonly ParamReport _paramReport;
        private readonly double _stepLost;

        public string Name => "Простой местного вагона";
        public RankingAspectType Type => RankingAspectType.DowntimeLocalTruck;
        public double MaxScorePenalty { get; }

        private readonly int _maxDowntime = 1000;

        public RankingAspectDowntimeLocalTruck(ParamReport paramReport, double maxScorePenalty, double stepLost)
        {
            _paramReport = paramReport;
            _stepLost = stepLost;
            MaxScorePenalty = maxScorePenalty;
        }
        public double GetLostScore()
        {
            var downtime = _paramReport.GetCalculatedParameter(typeof(ParameterDowntimeOfLocalTrains)).Value;
            if ((double)downtime > _maxDowntime)
            {
                return MaxScorePenalty;
            }
            var value = (int)Math.Floor((double)downtime / 15) * _stepLost;
            return Math.Min(value, MaxScorePenalty);
        }
    }
}
