using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second;


namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    class RankingAspecctShuntingBusyness : RankingAspectBusynessBase
    {
        public override string Name => "Загрузка маневрового локомотива";

        public override RankingAspectType Type => RankingAspectType.ShuntingBusyness;

        public RankingAspecctShuntingBusyness(ParamReport paramReport, double maxScorePenalty, double stepLost) : base(paramReport, maxScorePenalty, stepLost)
        {
            _busynessType = typeof(ParameterCountShunting);
        }
    }
}
