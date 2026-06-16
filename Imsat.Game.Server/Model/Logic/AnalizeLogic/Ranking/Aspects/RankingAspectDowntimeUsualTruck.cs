using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second;
using System;

namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    internal class RankingAspectDowntimeUsualTruck : IRankingAspect
    {
        private readonly ParamReport _paramReport;
        private readonly double _stepLost;

        public string Name => "Простой транзитного вагона без переработки";
        public RankingAspectType Type => RankingAspectType.DowntimeUsualTruck;
        public double MaxScorePenalty { get; }

        private readonly int _maxDowntime = 300;

        public RankingAspectDowntimeUsualTruck(ParamReport paramReport, double maxScorePenalty, double stepLost)
        {
            _paramReport = paramReport;
            _stepLost = stepLost;
            MaxScorePenalty = maxScorePenalty;
        }
        public double GetLostScore()
        {
            var downtime = _paramReport.GetCalculatedParameter(typeof(ParameterDowntimeOfUsualTrains)).Value;
            if ((double)downtime > _maxDowntime)
            {
                return MaxScorePenalty;
            }
            var value = (int)Math.Floor((double)downtime / 10) * _stepLost;
            return Math.Min(value, MaxScorePenalty);
        }
    }
}
