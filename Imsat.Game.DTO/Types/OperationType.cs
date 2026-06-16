using System;

namespace Imsat.Game.DTO
{
    [Serializable]
    public enum OperationType
    {
        /// <summary>
        /// Прибытие
        /// </summary>
        Arrival,
        /// <summary>
        /// Отправление
        /// </summary>
        Departure,
        /// <summary>
        /// Закрепление/Раскрепление
        /// </summary>
        Fixation,
        /// <summary>
        /// Сокращенная проба тормозов
        /// </summary>
        ReduceBrake,
        /// <summary>
        /// Техническое обслуживание вагонов
        /// </summary>
        TechService,
        /// <summary>
        /// Явка локомотивной бригады
        /// </summary>
        LocoCrewArrival,
        /// <summary>
        /// Смена бригад
        /// </summary>
        ChangingCrew,
        /// <summary>
        /// Техническое обслуживание локомотива
        /// </summary>
        LocomotiveTechService,
        /// <summary>
        /// Работа снегоуборочной машины
        /// </summary>
        Snowplow,
        /// <summary>
        /// Технологическое окно по обслуживанию пути
        /// </summary>
        TechServicePath,
        /// <summary>
        /// Метка прибытия поезда
        /// </summary>
        TrainMark,
        /// <summary>
        /// //Отцепка/прицепка локомотива
        /// </summary>
        Uncoupling,
        /// <summary>
        /// Коммерческий осмотр
        /// </summary>
        CommercialInspection,
        /// <summary>
        /// Маневровая работа
        /// </summary>
        ShuntingWork,
        /// <summary>
        /// Приемо-сдаточные операции
        /// </summary>
        AcceptanceAndDelivery,
        /// <summary>
        /// Выгрузка
        /// </summary>
        Unloading,
        /// <summary>
        /// Погрузка
        /// </summary>
        Loading,
        /// <summary>
        /// Отцепка/прицепка маневрового локомотива
        /// </summary>
        UncouplingShunting,
        /// <summary>
        /// Простой
        /// </summary>
        Downtime
    }

}
