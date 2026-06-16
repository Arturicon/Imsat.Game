using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First;
using System;

namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    class RankingAspectCrewEfficiency : IRankingAspect
    {
        private readonly ParamReport _paramReport;
        private readonly double _stepLost;
        private readonly int _maxEfficiency = 200;
        string IRankingAspect.Name => "Время локомотивной бригады от прибытия до сдачи ТПС";
        public RankingAspectType Type => RankingAspectType.CrewEfficiency;
        public double MaxScorePenalty { get; }


        public RankingAspectCrewEfficiency(ParamReport paramReport, double maxScorePenalty, double stepLost)
        {
            _paramReport = paramReport;
            MaxScorePenalty = maxScorePenalty;
            this._stepLost = stepLost;
        }
        double IRankingAspect.GetLostScore()
        {
            var changeCrewEfficiency = _paramReport.GetCalculatedParameter(typeof(ParameterChangeCrewEfficiency)).Value;
            if((double)changeCrewEfficiency> _maxEfficiency)
            {
                return MaxScorePenalty;
            }
            var value = (int)Math.Floor((double)changeCrewEfficiency / 10d) * _stepLost;
            return Math.Min(value, MaxScorePenalty);
        }
    }
}
