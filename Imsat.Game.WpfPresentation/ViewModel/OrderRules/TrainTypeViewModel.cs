using Imsat.Game.DTO;
using System.Linq;

namespace Imsat.Game.WpfPresentation.ViewModel.OrderRules
{
    public class TrainTypeViewModel: EnumBaseViewModel<TrainType, TrainTypeViewModel>
    {         
        public static TrainTypeViewModel Unknown { get; } = AvaliableTypes.Where(x => x.Value == TrainType.Unknown).First();
        public static implicit operator TrainTypeViewModel(TrainType value) => AvaliableTypes.Where(x => x.Value.Equals(value)).First();
        public static implicit operator TrainType(TrainTypeViewModel value) => value.Value;
    }

}
