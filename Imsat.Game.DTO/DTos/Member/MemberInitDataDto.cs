using System;
using System.Collections.Generic;


namespace Imsat.Game.DTO
{
    [Serializable]
    public class MemberInitDataDto
    {
        public string Member { get; set; }
        public Dictionary<Phase, List<InitialDataDto>> Data { get; set; } = new Dictionary<Phase, List<InitialDataDto>>();
    }
}

