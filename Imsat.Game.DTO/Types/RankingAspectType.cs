namespace Imsat.Game.DTO
{
    public enum RankingAspectType
    {
        /// <summary>
        /// Загрузка маневрового локомотива
        /// </summary>
        ShuntingBusyness,
        /// <summary>
        /// Загрузка приемщика поездов
        /// </summary>
        AccepterBusyness,
        /// <summary>
        /// Количество поездов принятых на станцию
        /// </summary>
        AcceptingTrains,
        /// <summary>
        /// Прием поезда на занятый путь (крушение)
        /// </summary>
        BusyAcepting,
        /// <summary>
        /// Время локомотивной бригады от прибытия до сдачи ТПС
        /// </summary>
        CrewEfficiency,
        /// <summary>
        /// Количество поездов отправленных со станции
        /// </summary>
        DepartureTrains,
        /// <summary>
        /// Отправления поезда без снятия закрепления
        /// </summary>
        DepartureWithoutFixation,
        /// <summary>
        /// Простой поезда на станции
        /// </summary>
        Downtime,
        /// <summary>
        /// Простой местного вагона
        /// </summary>
        DowntimeLocalTruck,
        /// <summary>
        /// Простой транзитного вагона без переработки
        /// </summary>
        DowntimeUsualTruck,
        /// <summary>
        /// Выполнение плана по погрузке
        /// </summary>
        LoadedPlan,
        /// <summary>
        /// Время локомотивной бригады от явки до отправления с поездом
        /// </summary>
        LocoCrew,
        /// <summary>
        /// Отцепка локомотива без закрепления поезда (уход подвижного состава)
        /// </summary>
        LocoUncopling,
        /// <summary>
        /// Загрузка бригады ПТО (осмотрщик-ремонтник вагонов)
        /// </summary>
        PTO,
        /// <summary>
        /// Загрузка приемосдатчика груза и багажа
        /// </summary>
        ReceiverBusyness,
        /// <summary>
        /// Загрузка сигналиста
        /// </summary>
        Signalist,
        /// <summary>
        /// Загрузка составителя поездов
        /// </summary>
        SostTrainBusyness,
        /// <summary>
        /// Остановка поезда у входного сигнала
        /// </summary>
        Stopping,
        /// <summary>
        /// Выполнение плана по выгрузке
        /// </summary>
        UnloadedPlan,
        /// <summary>
        /// Использование наряда локомотивных бригад
        /// </summary>
        UsedLocoCrew
    }

}
