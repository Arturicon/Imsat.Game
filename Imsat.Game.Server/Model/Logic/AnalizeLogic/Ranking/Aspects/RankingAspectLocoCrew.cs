using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First;
using System;

namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    class RankingAspectLocoCrew : IRankingAspect
    {
        private readonly ParamReport _paramReport;
        private readonly double _stepLost;

        string IRankingAspect.Name => "Время локомотивной бригады от явки до отправления с поездом";
        public RankingAspectType Type => RankingAspectType.LocoCrew;
        public double MaxScorePenalty { get; }
        private readonly int _maxEfficiency = 200;

        public RankingAspectLocoCrew(ParamReport paramReport, double maxScorePenalty, double stepLost)
        {
            _paramReport = paramReport;
            MaxScorePenalty = maxScorePenalty;
            this._stepLost = stepLost;
        }

        double IRankingAspect.GetLostScore()
        {
            var loceCrewEfficiency = _paramReport.GetCalculatedParameter(typeof(ParameterCountLoceCrewEfficiency)).Value;
            if ((double)loceCrewEfficiency > _maxEfficiency)
            {
                return MaxScorePenalty;
            }
            var value = (int)Math.Floor((double)loceCrewEfficiency / 10d) * _stepLost;
            return Math.Min(value, MaxScorePenalty);
        }
    }
}
