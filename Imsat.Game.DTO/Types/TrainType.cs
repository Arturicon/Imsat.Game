using System.ComponentModel;

namespace Imsat.Game.DTO
{
    public enum TrainType
    {
        [Description("Неизвестный")]
        Unknown,
        [Description("Транзитный")]
        UsualTrain,
        [Description("Смена локомотива")]
        P1LocoServeTrain,
        [Description("Грузовой")]
        P2ShuntingTrain        
    }
}
