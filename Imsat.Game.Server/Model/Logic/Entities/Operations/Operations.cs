using System;
using System.Collections.Generic;
using Imsat.Game.DTO;

namespace Imsat.Game.Model.Entities.Operations
{
    //Прибытие
    public class ArrivalOperation : Operation
    {
        public string TrainNumber { get; set; }
        public TrainType TrainType { get; set; } = TrainType.UsualTrain;
        public override OperationType Type => OperationType.Arrival;

        public ArrivalOperation() 
        { 
            this._defaultDuration = TimeSpan.FromMinutes(6); 
        }        
    }

    //Отправление
    public class DepartureOperation : Operation
    {
        public string TrainNumber { get; set; }
        public TrainType TrainType { get; set; } = TrainType.UsualTrain;
        public override OperationType Type => OperationType.Departure;
        public DepartureOperation()
        {
            this._defaultDuration = TimeSpan.FromMinutes(6);
        }
    }

    //Закрепление/Раскрепление
    public class FixationOperation : Operation
    {
        public override OperationType Type => OperationType.Fixation;
    }

    //Сокращенная проба тормозов
    public class ReduceBrakeOperation : Operation
    {
        public override OperationType Type => OperationType.ReduceBrake;
    }

    //Техническое обслуживание вагонов
    public class TechServiceOperation : Operation 
    {
        public string TrainNumber { get; set; }
        public override OperationType Type => OperationType.TechService;
    }

    //Явка локомотивной бригады
    public class LocoCrewArrivalOperation : Operation 
    {
        public string Station { get; set; }
        public TimeSpan ScheduleTime { get; set; }
        public override OperationType Type => OperationType.LocoCrewArrival;
    }

    //Смена бригад
    public class ChangingCrewOperation : Operation
    {
        public override OperationType Type => OperationType.ChangingCrew;
    }

    //Техническое обслуживание локомотива
    public class LocomotiveTechServiceOperation : Operation
    {
        public string TrainNumber { get; set; }
        public override OperationType Type => OperationType.LocomotiveTechService;
    }

    //Работа снегоуборочной машины
    public class SnowplowOperation : Operation
    {
        public override OperationType Type => OperationType.Snowplow;
        public SnowplowOperation()
        {
            this._defaultDuration = TimeSpan.FromMinutes(60);
        }
    }

    //Технологическое окно по обслуживанию пути
    public class TechServicePathOperation : Operation
    {
        public override OperationType Type => OperationType.TechServicePath;
        public TechServicePathOperation()
        {
            this._defaultDuration = TimeSpan.FromMinutes(60);
        } 
    }

    //Метка прибытия поезда
    public class TrainMarkOperation : Operation
    {
        public override OperationType Type => OperationType.TrainMark;
        public string TrainNumber { get; set; }
        public bool IsArrival => _railwayTrack == RailwayTrack.PeregonTop;
        public bool Active { get; set; } = true;
        public TrainMarkOperation()
        {
            this._defaultDuration = TimeSpan.FromMinutes(6);
        }
    }

    //Отцепка/прицепка локомотива
    public class UncouplingOperation : Operation
    {
        public override OperationType Type => OperationType.Uncoupling;
    }

    //Коммерческий осмотр
    public class CommercialInspectionOperation : Operation
    {
        public override OperationType Type => OperationType.CommercialInspection;
    }

    //Маневровая работа
    public class ShuntingWorkOperation : Operation
    {
        public override OperationType Type => OperationType.ShuntingWork;
        public string TrainNumber { get; set; }
        public ShuntingWorkOperation()
        {
            this._defaultDuration = TimeSpan.FromMinutes(20);
        }
    }

    //Приемо-сдаточные операции
    public class AcceptanceAndDeliveryOperation : Operation
    {
        public override OperationType Type => OperationType.AcceptanceAndDelivery;
    }

    //Выгрузка
    public class UnloadingOperation : Operation
    {
        public override OperationType Type => OperationType.Unloading;
    }

    //Погрузка
    public class LoadingOperation : Operation
    {
        public override OperationType Type => OperationType.Loading;
    }

    //Отцепка/прицепка маневрового локомотива
    public class UncouplingShuntingOperation : Operation
    {
        public override OperationType Type => OperationType.UncouplingShunting;
    }


    //Простой
    public class DowntimeOperatin : Operation
    {
        public override OperationType Type => OperationType.Downtime;
    }
}
