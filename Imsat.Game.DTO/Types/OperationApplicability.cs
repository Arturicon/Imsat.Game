using System;

namespace Imsat.Game.DTO
{
    [Serializable]
    public enum OperationApplicability
    {
        Unknown,
        Applicable, //используемы для ститистики
        NotApplicable //не используемые
    }
}
