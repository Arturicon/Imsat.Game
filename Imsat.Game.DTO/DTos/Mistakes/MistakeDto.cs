using System;
using System.Collections.Generic;

namespace Imsat.Game.DTO
{
    [Serializable]
    public class MistakeDto
    {
        public string Description { get; set; }
        public List<string> Ids { get; set; } = new List<string>();
        public string Subject { get; set; }
        public MistakeType MistakeType { get; set; }
        public MistakeGroup MistakeGroup { get;  set; }

    }
}
