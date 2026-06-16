using CommunityToolkit.Mvvm.Input;
using GalaSoft.MvvmLight;
using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.WpfPresentation.ViewModel.Settings;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;

namespace Imsat.Game.WpfPresentation.ViewModel
{
    public class GameModeVM : ViewModelBase
    {
        public ObservableCollection<ModeViewModel> Mods { get; set; }

        public GameModeVM()
        {
            Mods = new ObservableCollection<ModeViewModel>
            {
                new ModeViewModel(GameMode.AdminPanel),
            };
            Mods.First().IsChecked = true;
            foreach (var item in Mods)
            {
                item.PropertyChanged += TurnOffOtherCheckBoxes;
            }
        }

        public GameMode GetSelectedMode()
        {
            return Mods.First(x => x.IsChecked).Mode;
        }
        private void TurnOffOtherCheckBoxes(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ModeViewModel.IsChecked) && sender is ModeViewModel changedItem)
            {
                if (changedItem.IsChecked)
                {
                    foreach (var item in Mods.Where(i => i != changedItem))
                    {
                        item.IsChecked = false;
                    }
                }
            }
        }
    }

    public class ModeViewModel : ViewModelBase
    {
        private bool _isChecked;

        private GameMode _gameMode;

        public ModeViewModel(GameMode gameMode)
        {
            _gameMode = gameMode;
        }
        public string Name => _gameMode.GetDescription();
        public GameMode Mode => _gameMode;
        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked != value)
                {
                    _isChecked = value;
                    RaisePropertyChanged();
                }
            }
        }
    }
}
