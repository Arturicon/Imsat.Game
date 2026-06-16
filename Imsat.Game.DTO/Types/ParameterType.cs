using System;
using System.Collections.Generic;
using System.Text;

namespace Imsat.Game.DTO
{
    [Serializable]
    public enum ParameterType
    {
        /// <summary>
        /// Время локомотивной бригады от прибытия до сдачи ТПС
        /// </summary>
        ChangeCrewEfficiency,
        /// <summary>
        /// Количество поездов принятых на станцию
        /// </summary>
        CountArriving,
        /// <summary>
        /// Количество поездов отправленных со станции
        /// </summary>
        CountDeparture,
        /// <summary>
        /// Простой поезда на станции
        /// </summary>
        CountDowntime,
        /// <summary>
        /// Время локомотивной бригады от явки до отправления с поездом
        /// </summary>
        CountLoceCrewEfficiency,
        /// <summary>
        /// Загрузка сигналиста
        /// </summary>
        CountSignalist,
        /// <summary>
        /// Непроизводительное время использования инфраструктуры станции
        /// </summary>
        NotProdDowntime,
        /// <summary>
        /// Загрузка бригады ПТО (осмотрщик-ремонтник вагонов)
        /// </summary>
        RatioPTOBusyness,
        /// <summary>
        /// Загрузка ПТОЛ (слесарь по ремонту подвижного состава)
        /// </summary>
        RatioPTOLBusyness,
        /// <summary>
        /// Использование наряда локомотивных бригад
        /// </summary>
        RatioUsedLocomotiveCrew,
        /// <summary>
        /// Использование \"ниток\" графика"
        /// </summary>
        RatioUsedTrainMark,
        /// <summary>
        /// Загрузка приемщика поездов
        /// </summary>
        CountAccepterTrains,
        /// <summary>
        /// Погрузка
        /// </summary>
        CountLoading,
        /// <summary>
        /// Загрузка МОП
        /// </summary>
        CountMOP,
        /// <summary>
        /// Загрузка маневрового локомотива
        /// </summary>
        CountShunting,
        /// <summary>
        /// Выгрузка
        /// </summary>
        CountUnloading,
        /// <summary>
        /// Простой местного вагона
        /// </summary>
        DowntimeOfLocalTrains,
        /// <summary>
        /// Простой транзитного вагона без переработки
        /// </summary>
        DowntimeOfUsualTrains,
        /// <summary>
        /// Загрузка приемосдатчика
        /// </summary>
        CountReceiver,
        /// <summary>
        /// Загрузка составителя
        /// </summary>
        CountSostPoezdov,


        /// <summary>
        /// Количество не отправленных поездов 
        /// </summary>
        ReverseCountDeparture,
        /// <summary>
        /// Количество не поездов принятых на станцию
        /// </summary>
        CountNotArriving,
        /// <summary>
        /// Не выполнение загрузки приемосдатчика
        /// </summary>
        ReverseCountReceiver,
        /// <summary>
        /// Не выполнение загрузки приемщика поездов 
        /// </summary>
        ReverseCountAccepterTrains,
        /// <summary>
        /// Не выполнение загрузки маневрового локомотива 
        /// </summary>
        ReverseCountShunting,
        /// <summary>
        /// Не выполнение загрузки ПТО 
        /// </summary>
        ReverseRatioPTOBusyness,
        /// <summary>
        /// Не выполнение загрузки сигналиста
        /// </summary>
        ReverseCountSignalist,
        /// <summary>
        /// Не выполнение загрузки составителя
        /// </summary>
        ReverseCountSostPoezdov,
        /// <summary>
        /// Превышение нормы среднего простоя поезда на станции
        /// </summary>
        OutCountDowntime,
        /// <summary>
        /// Превышение нормы среднего простоя транзитного вагона без переработки
        /// </summary>
        OutDowntimeOfUsualTrains,
        /// <summary>
        /// Превышение нормы среднего простоя местного вагона
        /// </summary>
        OutDowntimeOfLocalTrains,
        /// <summary>
        /// Время превышения нормы времени от явки локомотивной бригады до отправления с поездом
        /// </summary>
        OutCountLoceCrewEfficiency,
        /// <summary>
        /// Время превышения нормы времени от прибытия локомотивной бригады с поездом до сдачи ТПС
        /// </summary>
        OutChangeCrewEfficiency,
        /// <summary>
        /// На сколько процентов не выполнен план по погрузке
        /// </summary>
        OutCountLoading,
        /// <summary>
        /// На сколько процентов не выполнен план по выгрузке 
        /// </summary>
        OutCountUnloading,
        /// <summary>
        /// Количество не задействованных локомотивных бригад
        /// </summary>
        OutRatioUsedLocomotiveCrew
    }
}
