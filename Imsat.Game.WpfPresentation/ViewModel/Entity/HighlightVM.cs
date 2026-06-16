using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using Imsat.Com.UngredForDummies;
using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using Ungred;

namespace Imsat.Game.WpfPresentation.ViewModel.Entity
{
    public class HighlightVM : ViewModelBase
    {
        private readonly string _docPath;
        private readonly int _pageIndex;
        private string _text;
        private readonly string[] _ids;

        public string Text
        {
            get { return _text; }
            set { _text = value; RaisePropertyChanged(); }
        }
        public HighlightVM(string docPath, int pageIndex, string text, params string[] ids)
        {
            _docPath = docPath;
            _pageIndex = pageIndex;
            _text = text;
            _ids = ids;
            CmdHighlight = new RelayCommand(CmdHighlightHandler);
        }

        public ICommand CmdHighlight { get; set; }
        private void CmdHighlightHandler()
        {
            try
            {
                var fileName = Path.GetFileName(_docPath);
                var ung = UngManager.Get(Path.Combine(FileMemberHelper._directoryPath, fileName));
                ung.Clear();
                ung.Highlight(_pageIndex, _ids);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}



