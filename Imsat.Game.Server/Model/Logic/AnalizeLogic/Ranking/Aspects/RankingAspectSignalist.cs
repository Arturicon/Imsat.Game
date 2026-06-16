using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First;

namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{

    class RankingAspectSignalist : RankingAspectBusynessBase
    {
        public RankingAspectSignalist(ParamReport paramReport, double maxScorePenalty, double stepLost) : base(paramReport, maxScorePenalty, stepLost)
        {
            _busynessType = typeof(ParameterCountSignalist);
        }

        public override string Name => "Загрузка сигналиста";
        public override RankingAspectType Type => RankingAspectType.Signalist;
    }
}
