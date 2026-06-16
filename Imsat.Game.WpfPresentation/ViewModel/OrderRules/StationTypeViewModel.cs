using Imsat.Game.DTO;
using System.Linq;

namespace Imsat.Game.WpfPresentation.ViewModel.OrderRules
{
    public class StationTypeViewModel : EnumBaseViewModel<StationType, StationTypeViewModel>
    {
        public static StationTypeViewModel Default { get; } = AvaliableTypes.Where(x => x.Value == StationType.One).First();
        public static implicit operator StationTypeViewModel(StationType value) => AvaliableTypes.Where(x => x.Value.Equals(value)).First();
        public static implicit operator StationType(StationTypeViewModel value) => value.Value;

    }

}
