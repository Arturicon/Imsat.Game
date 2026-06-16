using System;
using System.ComponentModel;
using System.Resources;

namespace Imsat.Game.DTO
{
    [Serializable]
    public enum RailwayTrack
    {
        [Description("Неизвестный")]
        Default = 0,
        [Description("1 путь")]
        One = 1,
        [Description("2 путь")]
        Two = 2,
        [Description("3 путь")]
        Three = 3,
        [Description("4 путь")]
        Four = 4,
        [Description("5 путь")]
        Five = 5,
        [Description("6 путь")]
        Six = 6,
        [Description("7 путь")]
        Seven = 7,
        [Description("8 путь")]
        Eight = 8,
        [Description("9 путь")]
        Nine = 9,
        [Description("10 путь")]
        Ten = 10,
        [Description("Перегон A-N")]
        PeregonTop = 11,
        [Description("Перегон N-B")]
        PeregonBottom = 12,
        [Description("Сигналист")]   
        Signalist = 13,
        [Description("Бригада ПТО")]
        PtoBrigade = 14,
        [Description("Бригада ПКО")]
        PkoBrigade = 15,
        [Description("ООО \"Завод Минваты\"")] 
        Factory_1 = 16,
        [Description("ОАО \"Кирпичный завод\"")]
        Factory_2 = 17,
        [Description("ООО \"Логистика 6PL\"")]
        Factory_3 = 18,
        [Description("Грузовой двор МЧ")]
        Factory_4 = 19,
        [Description("Составитель поездов")]
        SostPoezdov = 20,
        [Description("Приемосдатчик")]
        Receiver = 21,
        [Description("Маневровый локомотив")]
        Shunting = 22,
    }
}
