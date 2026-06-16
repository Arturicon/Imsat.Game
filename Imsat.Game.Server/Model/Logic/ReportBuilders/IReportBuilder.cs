using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Settings;
using System.Collections.Generic;

namespace Imsat.Game.Model.ReportBuilders
{
    interface IReportBuilder
    {
        MemberReport CreateReport(Member memberPack, ParamStandardSettings standardSettings, Phase currentPhase, int pageIndex, TrainPatternsCatalog trainPatternsCatalog);
    }
}
