using System;
using System.Collections.Generic;
using System.Text;

namespace Imsat.Game.DTO.DTos.Settings
{
    [Serializable]
    public class ParamStandardSettings
    {
        public int LoceCrewEfficiencyStandard { get; set; } = 78;
        public int DowntimeStandard { get; set; } = 247;
        public int DowntimeOfLocalTrainsStandard { get; set; } = 466;
        public int DowntimeOfUsualTrainsStandard { get; set; } = 126;
        public int CrewEfficiencyTPCStandard { get; set; } = 12;
        public int LoadingStandard { get; set; } = 350;
        public int UnloadingStandard { get; set; } = 350;
    }
}
