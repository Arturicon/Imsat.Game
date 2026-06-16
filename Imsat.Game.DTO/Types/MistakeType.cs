using System;
using System.ComponentModel;

namespace Imsat.Game.DTO
{
    [Serializable]
    public enum MistakeType
    {
        [Description("Отцепка локомотива без закрепления поезда")]
        UncouplingWithoutAnchors,
        [Description("Отправление поезда без снятия закрепления")]
        DepartureWithoutAnchors,
        [Description("Прием поезда на занятый путь")]
        BusyRailway,
        [Description("Остановка поезда у входного сигнала")]
        PlanUnperformed,
        [Description("Нарушен порядок операций")]
        Undefined,
        [Description("Длительность операции не соответствует заявленной")]
        WrongDutation,
        [Description("Время не соответствует заявленному")]
        WrongTime,
        [Description("Нитка не заявлена")]
        WrongMark,
        [Description("Одновременное выполнение недопустимого количества операций на разных путях")]
        ParallelOperation,
        [Description("Ошибка расстановки операций «Отцепка/прицепка локомотива» и «ТО локомотива»")]
        LocoAndUncoupling,
        [Description("На ПТОЛ больше двух локомотивов")]
        LocoOnPTOL,
        [Description("Cокращенная проба тормозов стартовала до начала смены бригады")]
        ChangeCrewControl,
        [Description("Пропущено ТО локомотива")]
        MissingLocoService,
        [Description("Пропущен поезд №")]
        MissingTrain,
        [Description("поезда не соответствует нитке")]
        WrongSchedule,
        [Description("Прием одного поезда на несколько путей (столкновение!)")]
        DoubleArriving,
        [Description("Одновременное оправление нескольких поездов (столкновение!)")]
        DoubleDeparture,
        [Description("Заявленная нитка отсутствует")]
        MissingMark,
        [Description("Кол-во поездов превышает кол-во явок локомотивный бригад")]
        LocoCrewCount,
        [Description("Тип поезда не соответствует заданному в настройках")]
        WrongType,
        [Description("Погрузочный путь не соответствует ожидаемому")]
        WrongLoadingWays


    }
}
