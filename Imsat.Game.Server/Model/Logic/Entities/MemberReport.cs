using Imsat.Game.Model.AnalizeLogic.CheckMistakes;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.Ranking;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Imsat.Game.Model.Entities
{
    public class MemberReport
    {
        public List<StationReport> StationReports { get; set; } = new List<StationReport>();
        public RankingReport RankingReport { get; set; }
        public List<IOperation> DefectiveOperations { get; set; } = new List<IOperation>();  
        /// <summary>
        /// Путь временного файла?
        /// </summary>
        public string DocPath { get; set; }
        public int PageIndex { get; set; }
        public string MemberName { get; set; }
    }
}
