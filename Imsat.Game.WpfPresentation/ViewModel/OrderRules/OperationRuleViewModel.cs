using System.Collections.Generic;

namespace Imsat.Game.WpfPresentation.ViewModel.OrderRules
{
    public class OperationRuleViewModel : AbstractOptionalRule
    {

        private OperationTypeViewModel _type = OperationTypeViewModel.None;
        public OperationTypeViewModel Type
        {
            get => _type;
            set=> Set(()=>Type, ref _type, value ?? OperationTypeViewModel.None);
        }
        public IReadOnlyCollection<OperationTypeViewModel> OperationTypes => OperationTypeViewModel.AvaliableTypes;

    }

}
