using System;
using System.Collections.Generic;

namespace Imsat.Game.DTO
{
    [Serializable]
    public class MemberReportDto
    {
        public List<StationReportDto> StationReports { get; set; } = new List<StationReportDto>();
        public RankingReportDto RankingReport { get; set; }
        public List<OperationDto> DefectiveOperations { get; set; } = new List<OperationDto>();    
        public string DocPath { get; set; }
        public int PageIndex { get; set; }
        public string MemberName { get; set; }
        public bool HasChanged {  get; set; }
        public byte[] Data { get; set; } = new byte[0];
    }
}
