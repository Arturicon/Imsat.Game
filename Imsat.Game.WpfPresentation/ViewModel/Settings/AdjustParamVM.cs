using GalaSoft.MvvmLight;
using Imsat.Game.DTO;

namespace Imsat.Game.WpfPresentation.ViewModel.Settings
{
    public class AdjustParamVM : ViewModelBase
    {
        private string _title = "";
        private string _measurement = "";
        private int _value;

        public AdjustParamVM(OperationType operationType, AdjustParamDto adjustParamDto)
        {
            _title = adjustParamDto.Title;
            _measurement = adjustParamDto.Measurement;
            _value = adjustParamDto.Value;
            Type = operationType;
        }
        public OperationType Type { get; set; }
        public string Title
        {
            get => _title; set
            {
                _title = value;
                RaisePropertyChanged();
            }
        }
        public string Measurement
        {
            get => _measurement; set
            {
                _measurement = value;
                RaisePropertyChanged();
            }
        }
        public int Value
        {
            get => _value; set
            {
                _value = value;
                RaisePropertyChanged();
            }
        }

        public AdjustParamVM Clone()
        {
            return MemberwiseClone() as AdjustParamVM;
        }
    }
}
