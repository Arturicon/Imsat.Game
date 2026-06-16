using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First;
using Imsat.Game.Model.Settings;
using System;

namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    class RankingAspectUsedLocoCrew : IRankingAspect
    {
        private readonly ParamReport _paramReport;
        private readonly SchemeData _schemeData;
        private readonly double _stepLost;

        string IRankingAspect.Name => "Использование наряда локомотивных бригад";
        public RankingAspectType Type => RankingAspectType.UsedLocoCrew;
        public double MaxScorePenalty { get; }

        public RankingAspectUsedLocoCrew(ParamReport paramReport, SchemeData schemeData, double maxScorePenalty, double stepLost)
        {
            _paramReport = paramReport;
            _schemeData = schemeData;
            _stepLost = stepLost;
            MaxScorePenalty = maxScorePenalty;
        }
        double IRankingAspect.GetLostScore()
        {
            var usedLocomotiveCrew = _paramReport.GetCalculatedParameter(typeof(ParameterUsedLocomotiveCrew)).Value;
            var value = (_schemeData.LocomotiveCrew - (int)usedLocomotiveCrew) * _stepLost;
            return Math.Min(value, MaxScorePenalty);
        }
    }
}
