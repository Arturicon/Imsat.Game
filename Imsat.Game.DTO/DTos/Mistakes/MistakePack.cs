using System;

namespace Imsat.Game.DTO
{
    [Serializable]
    public struct MistakePack
    {
        public string Member { get; set; }
        public MistakeType Mistake { get; set; }
    }
}
