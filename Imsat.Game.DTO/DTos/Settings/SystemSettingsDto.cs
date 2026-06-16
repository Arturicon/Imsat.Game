using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos.Settings;
using System;
using System.Linq;

namespace Imsat.Game.DTO.DTos.Settings
{
    [Serializable]
    public class SystemSettingsDto
    {
        public bool UpdateTimerIsOn { get; set; } = true; //update calculation
        public double UpdateClientTime { get; set; } = 1;
        public double UpdateServerTime { get; set; } = 1;
        public int HighlightTime { get; set; } = 4; //summaty table
        public double GameTime { get; set; } = 120;
        public double VideoTimeOut { get; set; } = 10; //the time-out between the possibility of showing videos
        public int CountOfVideo { get; set; } = 1; //the number of videos that can be shown at a time
        public Round CurrentRound { get; set; }
        public Phase CurrentPhase { get; set; }

        public ParamStandardSettings ParamStandardSetting { get; set; } = new ParamStandardSettings();
    
    }
}
