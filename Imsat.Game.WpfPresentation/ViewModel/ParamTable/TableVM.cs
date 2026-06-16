using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Imsat.Game.WpfPresentation.ViewModel.Table
{
    public class TableVM : ViewModelBase
    {
        public ObservableCollection<RowVM> Rows { get; set; } = new ObservableCollection<RowVM>();
        public ObservableCollection<CellVM> Headers { get; set; } = new ObservableCollection<CellVM>();

    }
}
