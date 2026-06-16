using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second;


namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    class RankingAspectAccepterBusyness : RankingAspectBusynessBase
    {
        public override string Name => "Загрузка приемщика поездов";
        public override RankingAspectType Type => RankingAspectType.AccepterBusyness;

        public RankingAspectAccepterBusyness(ParamReport paramReport, double maxScorePenalty, double stepLost) : base(paramReport, maxScorePenalty, stepLost)
        {
            _busynessType = typeof(ParameterCountAccepterTrains);
        }
    }
}
