using GalaSoft.MvvmLight;
using Imsat.Game.WpfPresentation.Settings;
using System.Threading;

namespace Imsat.Game.WpfPresentation.ViewModel.Reports.Summary
{
    public class SingleParamVM : ViewModelBase
    {
        private readonly SystemSettings _systemSettings;
        private bool _isChanged;
        private int _value;
        private Timer highlightTimer;

        public SingleParamVM(SystemSettings systemSettings)
        {
            _systemSettings = systemSettings;
        }

        public int Value
        {
            get { return _value; }
            set
            {
                if (_value != value)
                {
                    _value = value;
                    RaisePropertyChanged();
                    IsChanged = true;
                }
            }
        }
        public bool IsChanged
        {
            get { return _isChanged; }
            set
            {
                if (_isChanged != value)
                {
                    _isChanged = value;
                    RaisePropertyChanged();

                    if (_isChanged)
                    {
                        highlightTimer = new Timer(ResetIsChanged, null, _systemSettings.HighlightTime.Value * 1000, Timeout.Infinite);
                    }
                }
            }
        }


        private void ResetIsChanged(object state)
        {
            IsChanged = false;
            highlightTimer.Dispose();
        }
    }
}
