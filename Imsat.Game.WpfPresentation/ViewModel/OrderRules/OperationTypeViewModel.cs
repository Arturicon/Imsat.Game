using Imsat.Collections.Generic;
using Imsat.Game.DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Imsat.Game.WpfPresentation.ViewModel.OrderRules
{
    public class OperationTypeViewModel
    {
        public static implicit operator OperationTypeViewModel(OperationType? type) => AvaliableTypes.Where(x => x.Value == type).First();
        public static implicit operator OperationType?(OperationTypeViewModel vm) => vm.Value;

        public static OperationTypeViewModel Get(OperationType operationType)
        {
            return AvaliableTypes.First(x=>x.Value == operationType);
        }
        public static OperationTypeViewModel None { get; }=new OperationTypeViewModel { Value = null };
        public string Name { get
            {
                if (null == Value) return "Не определена";
                switch (Value.Value)
                {
                    case OperationType.Arrival: return "Прибытие";
                    case OperationType.Departure: return "Отправление";
                    case OperationType.Fixation: return "Закрепление/Раскрепление";
                    case OperationType.ReduceBrake: return "Сокращенная проба тормозов";
                    case OperationType.TechService: return "Техническое обслуживание вагонов";
                    case OperationType.LocoCrewArrival: return "Явка локомотивной бригады";
                    case OperationType.ChangingCrew: return "Смена бригад";
                    case OperationType.LocomotiveTechService: return "Техническое обслуживание локомотива";
                    case OperationType.Snowplow: return "Работа снегоуборочной машины";
                    case OperationType.TechServicePath: return "Технологическое окно по обслуживанию пути";
                    case OperationType.TrainMark: return "Метка прибытия поезда";
                    case OperationType.Uncoupling: return "Отцепка/прицепка локомотива";
                    case OperationType.CommercialInspection: return "Коммерческий осмотр";
                    case OperationType.ShuntingWork: return "Маневровая работа";
                    case OperationType.AcceptanceAndDelivery: return "Приемо-сдаточные операции";        
                    case OperationType.Unloading: return "Выгрузка";        
                    case OperationType.Loading: return "Погрузка";       
                    case OperationType.UncouplingShunting: return "Отцепка/прицепка маневрового локомотива";        
                    case OperationType.Downtime: return "Простой";
                    default: throw new InvalidOperationException();
                }
            }
        }
        public OperationType? Value { get; private set; }

        public static IReadOnlyCollection<OperationTypeViewModel> AvaliableTypes { get; } = GetAvaliableTypes().ToReadOnlyCollection();
        private static IEnumerable<OperationTypeViewModel> GetAvaliableTypes()
        {
            yield return None;
            foreach (var value in Enum.GetValues(typeof(OperationType)).OfType<OperationType>())
                yield return new OperationTypeViewModel { Value = value };
        }
        
    }

}
