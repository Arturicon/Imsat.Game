using System;
using System.Collections.Generic;
using System.Text;

namespace Imsat.Game.DTO.DTos
{
    public class UnloadParamsDto
    {
        public string Path { get; set; }
        public IEnumerable<Dictionary<string, object>> Files { get; set; }
    }
}
