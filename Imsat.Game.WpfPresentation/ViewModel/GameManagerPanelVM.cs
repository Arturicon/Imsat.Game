using GalaSoft.MvvmLight;
using Imsat.Game.DTO.Types;

namespace Imsat.Game.WpfPresentation.ViewModel
{
    public class GameManagerPanelVM : ViewModelBase
    {
        private bool _startButton = true;
        private bool _pauseButton;
        private bool _continueButton;
        private bool _restartButton;
        public bool StartButton
        {
            get { return _startButton; }
            set { _startButton = value; RaisePropertyChanged(); }
        }
        public bool PauseButton
        {
            get { return _pauseButton; }
            set { _pauseButton = value; RaisePropertyChanged(); }
        }
        public bool ContinueButton
        {
            get { return _continueButton; }
            set { _continueButton = value; RaisePropertyChanged(); }
        }
        public bool ResetButton
        {
            get { return _restartButton; }
            set { _restartButton = value; RaisePropertyChanged(); }
        }

        public void CheckButtonState(GamePlayState gameState)
        {
            switch (gameState)
            {
                case GamePlayState.None:
                    StartButton = true;
                    PauseButton = false;
                    ContinueButton = false;
                    ResetButton = false;
                    break;
                case GamePlayState.Play:
                    StartButton = false;
                    PauseButton = true;
                    ContinueButton = false;
                    ResetButton = false;
                    break;
                case GamePlayState.Pause:
                    StartButton = false;
                    PauseButton = false;
                    ContinueButton = true;
                    ResetButton = true;
                    break;
                case GamePlayState.Completed:
                    StartButton = false;
                    PauseButton = false;
                    ContinueButton = false;
                    ResetButton = true;
                    break;
                default: break;
            }
        }
    }
}
