using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second;


namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    class RankingAspectSostTrainBusyness : RankingAspectBusynessBase
    {
        public override string Name => "Загрузка составителя поездов";
        public override RankingAspectType Type => RankingAspectType.SostTrainBusyness;
        public RankingAspectSostTrainBusyness(ParamReport paramReport, double maxScorePenalty, double stepLost) : base(paramReport, maxScorePenalty, stepLost)
        {
            _busynessType = typeof(ParametersCountSostPoezdov);
        }
    }
}
