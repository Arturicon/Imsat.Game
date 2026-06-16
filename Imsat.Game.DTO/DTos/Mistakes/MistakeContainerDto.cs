using Imsat.Game.DTO;
using System;
using System.Collections.Generic;

namespace Imsat.Game.DTO
{
    [Serializable]
    public class MistakeContainerDto
    {
        public string Name { get; set; }
        public List<MistakeDto> Mistakes { get; set; } = new List<MistakeDto>();
    }
}
