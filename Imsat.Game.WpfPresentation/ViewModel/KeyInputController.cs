using GalaSoft.MvvmLight.Command;
using Imsat.Game.DTO;
using Imsat.Game.WpfPresentation.Media;
using Imsat.Game.WpfPresentation.ViewModel.Media;
using System.Windows.Input;

namespace Imsat.Game.WpfPresentation.ViewModel
{
    public class KeyInputController
    {
        public ICommand CmdKeyInput_T { get; }
        public ICommand CmdKeyInput_W { get; }
        public ICommand CmdKeyInput_E { get; }
        public ICommand CmdKeyInput_R { get; }
        public KeyInputController()
        {
            CmdKeyInput_T = new RelayCommand(KeyInputHandler_T);
            CmdKeyInput_W = new RelayCommand(KeyInputHandler_W);
            CmdKeyInput_E = new RelayCommand(KeyInputHandler_E);
            CmdKeyInput_R = new RelayCommand(KeyInputHandler_R);
        }


        private async void KeyInputHandler_T()
        {
            var vm = new VideoMistakeVM(VideoMistakeCatalog.VideoMistakes[MistakeType.UncouplingWithoutAnchors]);
            await DisplayDialogService.ShowModalPresentation(vm);
        }
        private async void KeyInputHandler_W()
        {
            var vm = new VideoMistakeVM(VideoMistakeCatalog.VideoMistakes[MistakeType.DepartureWithoutAnchors]);
            await DisplayDialogService.ShowModalPresentation(vm);
        }
        private async void KeyInputHandler_E()
        {
            var vm = new VideoMistakeVM(VideoMistakeCatalog.VideoMistakes[MistakeType.BusyRailway]);
            await DisplayDialogService.ShowModalPresentation(vm);
        }
        private async void KeyInputHandler_R()
        {
            var vm = new VideoMistakeVM(VideoMistakeCatalog.VideoMistakes[MistakeType.PlanUnperformed]);
            await DisplayDialogService.ShowModalPresentation(vm);
        }
    }
}
