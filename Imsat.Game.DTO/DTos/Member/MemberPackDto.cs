using System;
using System.Collections.Generic;


namespace Imsat.Game.DTO
{
    public class MemberPackDto
    {
        public string Name { get; set; }
        public int Id { get; set; }
        public DateTime LastChange { get; set; }
        public List<StationSettingsDto> CurrentPhaseSettings { get; set; }
    }
}
