using System;
using System.Collections.Generic;

namespace Imsat.Game.DTO
{
    [Serializable]
    public class RankingReportDto
    {
        public string MemberName { get; set; }
        public double Score { get; set; }
        public List<RankAspectDto> Details { get; set; } = new List<RankAspectDto>();
    }
}
