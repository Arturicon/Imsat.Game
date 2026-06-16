using GalaSoft.MvvmLight;
using System.Collections.ObjectModel;

namespace Imsat.Game.WpfPresentation.ViewModel.Table
{
    public class RowVM : ViewModelBase
    {
        public ObservableCollection<CellVM> Cells { get; set; } = new ObservableCollection<CellVM>();
    }
}
