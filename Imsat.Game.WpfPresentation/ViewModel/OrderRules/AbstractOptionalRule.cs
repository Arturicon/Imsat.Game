namespace Imsat.Game.WpfPresentation.ViewModel.OrderRules
{
    public class AbstractOptionalRule : AbstractRuleViewModel
    {
        private bool _optional;
        public bool Optional
        {
            get => _optional;
            set => Set(() => Optional, ref _optional, value);
        }
    }

}
