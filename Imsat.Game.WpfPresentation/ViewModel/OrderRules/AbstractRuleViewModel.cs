using GalaSoft.MvvmLight;

namespace Imsat.Game.WpfPresentation.ViewModel.OrderRules
{
    public class AbstractRuleViewModel : ViewModelBase
    {
        private bool _isActive=true;
        public bool IsActive
        {
            get => _isActive;
            set => Set(() => IsActive, ref _isActive, value);
        }
    }
    

}
