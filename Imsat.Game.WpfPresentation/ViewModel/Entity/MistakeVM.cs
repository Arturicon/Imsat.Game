using GalaSoft.MvvmLight;
using Imsat.Game.DTO;

namespace Imsat.Game.WpfPresentation.ViewModel.Entity
{
    public class MistakeVM : ViewModelBase
    {
        private string _description;
        private HighlightVM _highlightVM;
        private int _number;
        private string _subject;
        
        public HighlightVM HighlightVM
        {
            get { return _highlightVM; }
            set { _highlightVM = value; RaisePropertyChanged(); }
        }
        public string Description
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged(); }
        }

        public int Number
        {
            get { return _number; }
            set { _number = value; RaisePropertyChanged(); }
        }

        public string Subject
        {
            get { return _subject; }
            set { _subject = value; RaisePropertyChanged(); }
        }
        
        public MistakeVM(MistakeDto mistake, string docPath, int pageIndex, int number)
        {
            HighlightVM = new HighlightVM(docPath, pageIndex, "Просмотр", mistake.Ids.ToArray());
            Description = mistake.Description;
            Number = number;
            Subject = mistake.Subject;
        }
    }
}
