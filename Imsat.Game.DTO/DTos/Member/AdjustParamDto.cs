using System;

namespace Imsat.Game.DTO
{
    public class AdjustParamDto 
    {
        public string Title { get; set; } = "";
        public string Measurement { get; set; } = "";
        public int Value {  get; set; }

        public AdjustParamDto Clone()
        {
            return MemberwiseClone() as AdjustParamDto; 
        }
    }
}
