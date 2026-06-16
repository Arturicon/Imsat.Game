using GalaSoft.MvvmLight;
using Imsat.Game.DTO;
using System.Collections.ObjectModel;
using System.Linq;

namespace Imsat.Game.WpfPresentation.ViewModel.Entity
{
    public class TrainVM : ViewModelBase
    {
        private string _index;
        public string Index
        {
            get { return _index; }
            set { _index = value; RaisePropertyChanged(); }
        }
        private string _name;
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged(); }
        }

        private string _status;
        public string Status
        {
            get { return _status; }
            set { _status = value; RaisePropertyChanged(); }
        }

        private bool _isCorrect;
        public bool IsCorrect
        {
            get { return _isCorrect; }
            set { _isCorrect = value; RaisePropertyChanged(); }
        }
        public ObservableCollection<MistakeVM> Mistakes { get; set; } = new ObservableCollection<MistakeVM>();
        public TrainVM(TrainDto train, string docPath, int pageIndex, int index)
        {
            Index = index.ToString();
            Name = train.Name;
            foreach (var mistake in train.Mistakes)
            {
                Mistakes.Add(new MistakeVM(mistake, docPath, pageIndex, index));
            }
            IsCorrect = !train.Mistakes.Any();
            if (IsCorrect)
            {
                Status = "Допущен до расчетов";
            }
            else
            {
                Status = "Не допущен до расчетов";
            }
        }
    }
}
