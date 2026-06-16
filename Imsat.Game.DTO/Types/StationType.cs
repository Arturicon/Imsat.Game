using System;
using System.ComponentModel;

namespace Imsat.Game.DTO
{
    [Serializable]
    public enum StationType
    {
        [Description("Станция 1")]
        One,
        [Description("Станция 2")]
        Two,
    }
}
