using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second;

namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    class RankingAspectReceiverBusyness : RankingAspectBusynessBase
    {
        public override string Name => "Загрузка приемосдатчика груза и багажа";
        public RankingAspectReceiverBusyness(ParamReport paramReport, double maxScorePenalty, double stepLost) : base(paramReport, maxScorePenalty, stepLost)
        {
            _busynessType = typeof(ParametersCountReceiver);
        }
        public override RankingAspectType Type => RankingAspectType.ReceiverBusyness;
    }
}
