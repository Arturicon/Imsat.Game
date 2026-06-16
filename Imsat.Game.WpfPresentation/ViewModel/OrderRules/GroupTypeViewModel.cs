using System.Linq;

namespace Imsat.Game.WpfPresentation.ViewModel.OrderRules
{
    public class GroupTypeViewModel : EnumBaseViewModel<GroupType, GroupTypeViewModel>
    {        
        public static implicit operator GroupTypeViewModel(GroupType type) => AvaliableTypes.Where(x => x.Value == type).First();
        public static implicit operator GroupType(GroupTypeViewModel vm) => vm.Value;
        public static GroupTypeViewModel Default { get; } = GroupType.Serial;
    }

}
