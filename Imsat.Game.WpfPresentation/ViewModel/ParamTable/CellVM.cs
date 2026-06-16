using GalaSoft.MvvmLight;

namespace Imsat.Game.WpfPresentation.ViewModel.Table
{
    public class CellVM : ViewModelBase
    {
        public string Value { get; set; }
        public int Width { get; set; }

        public CellVM(string value, int width)
        {
            Value = value;
            Width = width;
        }
    }
}
