using GalaSoft.MvvmLight;
using Imsat.Game.DTO;
using System.Collections.ObjectModel;

namespace Imsat.Game.WpfPresentation.ViewModel.Entity
{
    public class WrongOperationVM : ViewModelBase
    {
        public string Index { get; set; }
        public string Name { get; set; }
        public ObservableCollection<MistakeVM> Mistakes { get; set; } = new ObservableCollection<MistakeVM>();

        public WrongOperationVM(MistakeContainerDto operation, string docPath, int pageIndex, int index) 
        {
            Index = index.ToString();
            Name = operation.Name;
            foreach (var mistake in operation.Mistakes)
            {
                Name = mistake.Subject;
                Mistakes.Add(new MistakeVM(mistake, docPath, pageIndex, index));
            }
        }
    }
}
