using CommunityToolkit.Mvvm.Input;
using GalaSoft.MvvmLight;
using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.WpfPresentation.Services;
using Imsat.Game.WpfPresentation.Services.Interfaces;
using Imsat.Game.WpfPresentation.Settings;
using Imsat.Services;
using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Imsat.Game.WpfPresentation.ViewModel.Settings
{
    public class SystemSettingsVM : ViewModelBase, IInitNotifyService
    {
        #region private fields
        private readonly GameHttpService _gameService;
        private bool _updateTimerIsOn;
        private double _updateTime;
        private double _updateServerTime;
        private int _highlightTime;
        private double _gameTime;
        private double _videoTimeOut;
        private int _countOfVideo;
        private Phase _phase;
        private Round _round;
 

        private int _loceCrewEfficiencyStandard;
        private int _downtimeStandard;
        private int _downtimeOfLocalTrainsStandard;
        private int _downtimeOfUsualTrainsStandard;
        private int _crewEfficiencyTPCStandard;
        private int _loadingStandard;
        private int _unloadingStandard;

        private IPopupNotifyService _notifyService;
        #endregion

        #region properties


        public int LoceCrewEfficiencyStandard
        {
            get { return _loceCrewEfficiencyStandard; }
            set {  _loceCrewEfficiencyStandard = value; RaisePropertyChanged(); }
        }
        public int DowntimeStandard
        {
            get { return _downtimeStandard; }
            set { _downtimeStandard = value; RaisePropertyChanged(); }
        }
        public int DowntimeOfLocalTrainsStandard
        {
            get { return _downtimeOfLocalTrainsStandard; }
            set { _downtimeOfLocalTrainsStandard = value; RaisePropertyChanged(); }
        }
        public int DowntimeOfUsualTrainsStandard
        {
            get { return _downtimeOfUsualTrainsStandard; }
            set { _downtimeOfUsualTrainsStandard = value; RaisePropertyChanged(); }
        }
        public int CrewEfficiencyTPCStandard
        {
            get { return _crewEfficiencyTPCStandard; }
            set { _crewEfficiencyTPCStandard = value; RaisePropertyChanged(); }
        }
        public int LoadingStandard
        {
            get { return _loadingStandard; }
            set { _loadingStandard = value; RaisePropertyChanged(); }
        }
        public int UnloadingStandard
        {
            get { return _unloadingStandard; }
            set { _unloadingStandard = value; RaisePropertyChanged(); }
        }

        public bool UpdateTimerIsOn
        {
            get { return _updateTimerIsOn; }
            set { _updateTimerIsOn = value; RaisePropertyChanged(); }
        }
        public double UpdateTime
        {
            get { return _updateTime; }
            set { _updateTime = value; RaisePropertyChanged(); }
        }
        public double UpdateServerTime
        {
            get { return _updateServerTime; }
            set { _updateServerTime = value; RaisePropertyChanged(); }
        }
        public int HighlightTime
        {
            get { return _highlightTime; }
            set { _highlightTime = value; RaisePropertyChanged(); }
        }
        public double GameTime
        {
            get { return _gameTime; }
            set { _gameTime = value; RaisePropertyChanged(); }
        }
        public double VideoTimeOut
        {
            get { return _videoTimeOut; }
            set { _videoTimeOut = value; RaisePropertyChanged(); }
        }
        public int CountOfVideo
        {
            get { return _countOfVideo; }
            set { _countOfVideo = value; RaisePropertyChanged(); }
        }
        public Phase Phase
        {
            get { return _phase; }
            set { _phase = value; RaisePropertyChanged(); }
        }
        public Round Round
        {
            get { return _round; }
            set { _round = value; RaisePropertyChanged(); }
        }

        #endregion

        public SystemSettings SystemSettings { get; private set; }


        public ICommand CmdSave { get; set; }
        public ICommand CmdReset { get; set; }

        public SystemSettingsVM(SystemSettings settings, GameHttpService gameService)
        {
            SystemSettings = settings;
            _gameService = gameService;
            SetValues(settings);
            CmdSave = new RelayCommand(SaveHandler);
            CmdReset = new RelayCommand(ResetHanlder);
        }

        public void ResetHanlder()
        {
            SetValues(SystemSettings);
        }

        public async void SaveHandler()
        {
            SystemSettings.VideoTimeOut.Value = VideoTimeOut;
            SystemSettings.CountOfVideo.Value = CountOfVideo;
            SystemSettings.CurrentPhase.Value = Phase;
            SystemSettings.CurrentRound.Value = Round;
            SystemSettings.GameTime.Value = GameTime;
            SystemSettings.HighlightTime.Value = HighlightTime;
            SystemSettings.UpdateClientTime.Value = UpdateTime;
            SystemSettings.UpdateServerTime.Value = UpdateServerTime;
            SystemSettings.UpdateTimerIsOn.Value = UpdateTimerIsOn;

            SystemSettings.LoceCrewEfficiencyStandard.Value = LoceCrewEfficiencyStandard;
            SystemSettings.DowntimeStandard.Value = DowntimeStandard;
            SystemSettings.DowntimeOfLocalTrainsStandard.Value = DowntimeOfLocalTrainsStandard;
            SystemSettings.DowntimeOfUsualTrainsStandard.Value = DowntimeOfUsualTrainsStandard;
            SystemSettings.CrewEfficiencyTPCStandard.Value = CrewEfficiencyTPCStandard;
            SystemSettings.LoadingStandard.Value = LoadingStandard;
            SystemSettings.UnloadingStandard.Value = UnloadingStandard;


            //await _gameService.SaveSystemSettings(SystemSettings, SystemSettings.GameId);
            AppSettingsViewModel.Instance.DoSave();
            if(_notifyService!=null)
                await _notifyService.ShowNotification("Сохранено", TimeSpan.FromSeconds(1.5));
        }

        private void SetValues(SystemSettings settings)
        {
            UpdateTimerIsOn = settings.UpdateTimerIsOn.Value;
            UpdateTime = settings.UpdateClientTime.Value;
            UpdateServerTime = settings.UpdateServerTime.Value;
            GameTime = settings.GameTime.Value;
            VideoTimeOut = settings.VideoTimeOut.Value;
            CountOfVideo = settings.CountOfVideo.Value;
            Phase = settings.CurrentPhase.Value;
            Round = settings.CurrentRound.Value;
            HighlightTime = settings.HighlightTime.Value;

            LoceCrewEfficiencyStandard = settings.LoceCrewEfficiencyStandard.Value;
            DowntimeStandard = settings.DowntimeStandard.Value;
            DowntimeOfLocalTrainsStandard = settings.DowntimeOfLocalTrainsStandard.Value;
            DowntimeOfUsualTrainsStandard = settings.DowntimeOfUsualTrainsStandard.Value;
            CrewEfficiencyTPCStandard = settings.CrewEfficiencyTPCStandard.Value;
            LoadingStandard = settings.LoadingStandard.Value;
            UnloadingStandard = settings.UnloadingStandard.Value;
        }

        void IInitNotifyService.Init(IPopupNotifyService notifyService)
        {
            _notifyService = notifyService;
        }
    }
}
