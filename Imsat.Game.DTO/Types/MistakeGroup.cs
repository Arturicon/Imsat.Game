using System;
using System.ComponentModel;

namespace Imsat.Game.DTO
{
    [Serializable]
    public enum MistakeGroup
    {
        [Description("Некорректный состав операций")]
        Structural,
        [Description("Ошибка на уровне правил игры")]
        Conceptual

    }
}
