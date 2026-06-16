using Imsat.Game.Model.AnalizeLogic.CheckMistakes;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.Ranking;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using System.Collections.Generic;

namespace Imsat.Game.Model.Entities
{
    public class StationReport
    {
        public string StationName { get; set; }
        public ParamReport ParamReport { get; set; }
        public List<IOperation> UnknownOperation { get; set; } = new List<IOperation>();
        public MistakeReport MistakeReport { get; set; }
        public RankingReport RankingReport { get; set; }
    }
}
