using System;
using System.Collections.Generic;

namespace Imsat.Game.DTO
{
    [Serializable]
    public class StationReportDto
    {
        public string StationName { get; set; }
        public ParamReportDto ParamReport { get; set; }
        public List<OperationDto> UnknownOperation { get; set; } = new List<OperationDto>();
        public MistakeReportDto MistakeReport { get; set; }
        public RankingReportDto RankingReport { get; set; }
    }
}
