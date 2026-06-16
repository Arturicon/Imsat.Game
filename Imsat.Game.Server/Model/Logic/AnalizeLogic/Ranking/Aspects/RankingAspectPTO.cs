using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First;
using Imsat.Game.DTO;
using System;

namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    class RankingAspectPTO : RankingAspectBusynessBase
    {
        public RankingAspectPTO(ParamReport paramReport, double maxScorePenalty, double stepLost) : base(paramReport, maxScorePenalty, stepLost)
        {
            _busynessType = typeof(ParameterRatioPTOBusyness);
        }

        public override string Name => "Загрузка бригады ПТО (осмотрщик-ремонтник вагонов)";
        public override RankingAspectType Type => RankingAspectType.PTO;
    }
}
