using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Imsat.Game.WpfPresentation.ViewModel.Reports;
using System.Windows.Input;
using GalaSoft.MvvmLight.Command;
using Imsat.Services;
using Imsat.Services.Dialog;
using System.Linq;
using Imsat.Game.WpfPresentation.ViewModel.Settings;
using System.Threading.Tasks;
using Imsat.Game.WpfPresentation.ViewModel.Reports.Summary;
using Imsat.Game.WpfPresentation.ViewModel.Media;
using Imsat.Game.WpfPresentation.Services.Interfaces;
using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using System.Windows;
using Imsat.Game.WpfPresentation.Settings;
using Imsat.Game.WpfPresentation.Media;
using Imsat.Game.WpfPresentation.Services;
using Imsat.Game.WpfPresentation.WordReports;
using Imsat.Formats;

namespace Imsat.Game.WpfPresentation.ViewModel
{

    public abstract class GameModelVM : ViewModelBase, IInitNotifyService
    {
        protected string _memberCount;
        protected string _identity;
        protected bool _isPanelVisible;
        protected readonly GameHttpService _gameService;
        protected readonly GameTimerVM _gameTimerVm;
        protected readonly SystemSettingsVM _systemSettingsVm;
        protected readonly CmdStartupSettings _startupSettings;
        protected readonly ClientGameTimer _clientGameTimer;
        protected readonly MembersSettingsVM _membersSettingsVm;
        protected readonly MediaManager _mediaManager;
        protected readonly UpdateTimer _updateTimer;
        protected object _locker = new object();
        protected bool _isAvailable = true;


        public GameModelVM(GameHttpService gameService, ReportParamVM reportParamVM, ReportParamVM reportNewParamVm, ReportRankingVM reportRankingVM, ReportSummaryVM reportSummaryVm,
    GameTimerVM gameTimerVm, UpdateTimer updateTimer, SystemSettingsVM systemSettingsVm, CmdStartupSettings startupSettings, ClientGameTimer clientGameTimer,
    MembersSettingsVM membersSettingsVm, MediaManager mediaManager)
        {
            _gameService = gameService;
            ReportRankingVm = reportRankingVM;
            ReportParamVm = reportParamVM;
            ReportSummaryVm = reportSummaryVm;
            ReportNewParamVm = reportNewParamVm;
            _gameTimerVm = gameTimerVm;
            _systemSettingsVm = systemSettingsVm;
            _startupSettings = startupSettings;
            _clientGameTimer = clientGameTimer;
            _membersSettingsVm = membersSettingsVm;
            _mediaManager = mediaManager;
            _updateTimer = updateTimer;

            CmdUnloadWord = new RelayCommand(UnloadWordHandler);

            CmdStopGame = new RelayCommand(() => GameControlHandler(StopGameHandler));
            CmdContinueGame = new RelayCommand(() => GameControlHandler(ContinueGameHandler));
            CmdResetGame = new RelayCommand(() => GameControlHandler(ResetGameHandler));

            _updateTimer.SetUpdateTimer(true, _systemSettingsVm.SystemSettings.UpdateClientTime.Value);
            _updateTimer.ElapsedEvent += async (s, e) => await ShowGameResultAsync();
            clientGameTimer.SecondEvent += (second) => QueryGameState();
            //_systemSettingsVm.SystemSettings.UpdateTimerIsOn.ChangedEvent += (isOn) => _updateTimer.SetUpdateTimer(isOn, _systemSettingsVm.SystemSettings.UpdateClientTime.Value);
            _systemSettingsVm.SystemSettings.UpdateClientTime.ChangedEvent += (time) => _updateTimer.SetUpdateTimer(_systemSettingsVm.SystemSettings.UpdateTimerIsOn.Value, time);
            App.GameSessionId.ChangedEvent += (value) => Identity = $"Идентификатор: {value}";
        }

        public GameTimerVM GameTimer => _gameTimerVm;
        public string MemberCount
        {
            get { return _memberCount; }
            set { _memberCount = value; RaisePropertyChanged(); }
        }

        public ReportParamVM ReportParamVm { get; private set; }
        public ReportParamVM ReportNewParamVm { get; private set; }
        public ReportRankingVM ReportRankingVm { get; set; }
        public ObservableCollection<ReportMemberMistakeVM> MistakeReports { get; } = new ObservableCollection<ReportMemberMistakeVM>();
        public ObservableCollection<ReportDefectiveOperationsVM> DefectiveOperations { get; } = new ObservableCollection<ReportDefectiveOperationsVM>();


        private ReportMemberMistakeVM _selectedMistakeReport;
        public ReportMemberMistakeVM SelectedMistakeReport
        {
            get => _selectedMistakeReport;
            set
            {
                _selectedMistakeReport = value;
                RaisePropertyChanged();
                MistakesUpdated(value);
            }
        }

        private ReportDefectiveOperationsVM _selectedDefectiveOperationReport;
        public ReportDefectiveOperationsVM SelectedDefectiveOperationReport
        {
            get => _selectedDefectiveOperationReport;
            set
            {
                _selectedDefectiveOperationReport = value;
                RaisePropertyChanged();
                DefectOpersUpdated(value);
            }
        }


        public GameManagerPanelVM GameManagerPanelVm { get; set; } = new GameManagerPanelVM();


        public ReportSummaryVM ReportSummaryVm { get; }
        public bool IsPanelVisible
        {
            get => _isPanelVisible;
            set { _isPanelVisible = value; RaisePropertyChanged(); }
        }
        public string Identity
        {
            get => _identity;
            set { _identity = value; RaisePropertyChanged(); }
        }
        public ICommand CmdUnloadWord { get; set; }

        public ICommand CmdStartGame { get; set; }
        public ICommand CmdStopGame { get; set; }
        public ICommand CmdContinueGame { get; set; }
        public ICommand CmdResetGame { get; set; }

        protected IPopupNotifyService _notifyService;
        protected GamePlayState _currentGameState;


        public bool IsAvailable
        {
            get { return _isAvailable; }
            set { _isAvailable = value; RaisePropertyChanged(); }
        }




        public virtual async Task<bool> Run()
        {
            var result = await CreateGame();
            if (result)
                _membersSettingsVm.BuildInitData();
            return result;
        }

        private async Task QueryGameState()
        {
            var result = await _gameService.GetGameState(App.GameSessionId.Value);
            if (!result.IsSuccess)
            {
                //todo Log
                return;
            }
            switch (result.Value.State)
            {
                case GamePlayState.Completed:
                    Application.Current.Dispatcher.Invoke(() => _mediaManager.PlayAudio("gudok-poezda.mp3"));
                    if (_currentGameState != result.Value.State)
                    {
                        _currentGameState = result.Value.State;
                        _clientGameTimer.Stop();
                    }
                    break;
                case GamePlayState.Pause:
                case GamePlayState.None:
                    if (_currentGameState != result.Value.State)
                    {
                        _currentGameState = result.Value.State;
                        _clientGameTimer.Stop();
                    }
                    break;
                case GamePlayState.Play:
                    if (_currentGameState != GamePlayState.Play)
                    {
                        _currentGameState = GamePlayState.Play;
                        _clientGameTimer.Start();
                    }
                    break;

            }
            _gameTimerVm.UpdateView((TimeSpan)result.Value.Countdown);
            GameManagerPanelVm.CheckButtonState(_currentGameState);
        }


        public void Init(IPopupNotifyService notifyService)
        {
            _notifyService = notifyService;
        }

        #region updateView

        protected async Task ShowMessage(IEnumerable<string> errors, string text = "")
        {
            int index = 0;
            errors = errors.Select(x => $"{index++}) {x}");
            if (errors.Any())
            {
                var message = $"{text}{errors.Aggregate((i, j) => i + j)} ";
                MessageBox.Show(message);
            }
        }
        protected async void ShowVideoMistakes(CalculationResult calculationResult)
        {
            if (calculationResult.MistakePacks == null || !calculationResult.MistakePacks.Any())
                return;

            foreach (var mistake in calculationResult.MistakePacks)
            {
                var vm = new VideoMistakeVM(VideoMistakeCatalog.VideoMistakes[mistake.Mistake]);
                await DisplayDialogService.ShowModalPresentation(vm);
            }

        }

        protected void BuildSummaryReport(IEnumerable<MemberReportDto> members)
        {
            ReportSummaryVm.SetData(members);
        }

        public async Task ShowGameResultAsync()
        {
            if (_currentGameState != GamePlayState.Play)
                return;
            var apiResult = await _gameService.GetCalculationResult(App.GameSessionId.Value);
            var result = apiResult.Value;
            if (result == null)
                return;

            Task.Run(() => UpdateFiles(result.MemberReports.Where(x => x.HasChanged)));
            lock (_locker)
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    BuildParamTable(result.MemberReports);
                    BuildRankingReport(result.MemberReports);
                    BuildMistakeReports(result.MemberReports);
                    BuildDefectiveOperationReports(result.MemberReports);
                    BuildSummaryReport(result.MemberReports);
                    ShowVideoMistakes(result);
                    //_membersSettingsVm.BuildInitData();
                });
                if (!IsPanelVisible)
                    IsPanelVisible = true;
            }
            if (result.Errors.Any())
                await ShowMessage(result.Errors);
        }


        protected void UpdateFiles(IEnumerable<MemberReportDto> members)
        {
            foreach (var member in members)
            {
                FileMemberHelper.Save(member.MemberName, member.Data);
            }
        }
        protected void BuildRankingReport(IEnumerable<MemberReportDto> members)
        {
            ReportRankingVm.AddMemberRank(members.Select(x => x.RankingReport));
        }

        protected void BuildDefectiveOperationReports(IEnumerable<MemberReportDto> reports)
        {
            DefectiveOperations.Clear();
            foreach (var report in reports)
            {
                DefectiveOperations.Add(new ReportDefectiveOperationsVM(report));
            }
            if (reports.Any())
            {
                _selectedDefectiveOperationReport = DefectiveOperations.First();
                RaisePropertyChanged(nameof(SelectedDefectiveOperationReport));
            }
        }
        protected void BuildMistakeReports(IEnumerable<MemberReportDto> reports)
        {
            var selectedState = SelectedState();
            MistakeReports.Clear();
            foreach (var report in reports)
            {
                MistakeReports.Add(new ReportMemberMistakeVM(report));
            }
            if (MistakeReports.Any())
            {
                if (selectedState != default)
                {
                    _selectedMistakeReport = MistakeReports.First(x => x.MemberName == selectedState.name);
                    _selectedMistakeReport.Selected = _selectedMistakeReport.StationMistakeReports[selectedState.station];
                }
                else
                {
                    _selectedMistakeReport = MistakeReports.First();
                }
                RaisePropertyChanged(nameof(SelectedMistakeReport));
            }

            (string name, int station) SelectedState()
            {
                if (!MistakeReports.Any() || _selectedMistakeReport is null)
                    return default;
                var member = _selectedMistakeReport.MemberName;
                var stationIndex = _selectedMistakeReport.StationMistakeReports.IndexOf(_selectedMistakeReport.Selected);
                return (member, stationIndex);
            }
        }
        protected void BuildParamTable(IEnumerable<MemberReportDto> reports)
        {
            ReportParamVm.BuildParamTable(reports, ParameterGroup.Old);
            ReportNewParamVm.BuildParamTable(reports, ParameterGroup.New);
        }
        protected void DefectOpersUpdated(ReportDefectiveOperationsVM value)
        {
            var index = DefectiveOperations.IndexOf(value);
            if (index == -1)
                return;
            _selectedMistakeReport = MistakeReports[index];
            RaisePropertyChanged(nameof(SelectedMistakeReport));
        }
        protected void MistakesUpdated(ReportMemberMistakeVM value)
        {
            var index = MistakeReports.IndexOf(value);
            if (index == -1)
                return;
            _selectedDefectiveOperationReport = DefectiveOperations[index];
            RaisePropertyChanged(nameof(SelectedDefectiveOperationReport));
        }

        #endregion

        #region handlers


        public async void GameControlHandler(Func<Task> func)
        {
            if (!IsAvailable) return;
            IsAvailable = false;
            try
            {
                var result = func?.Invoke();
                await result!;
            }
            catch
            {
                await _notifyService.ShowNotification("Ошибка", TimeSpan.FromSeconds(1.5));
            }
            finally
            {
                IsAvailable = true;
            }
        }

        public abstract Task<bool> CreateGame();

        protected async Task StartGameHandler(GameMode mode)
        {
            var settingResult = await _gameService.SaveMemberSettings(_membersSettingsVm.MemberInitDataVMs.Select(x => x.InitialDataVMs).SelectMany(y => y.Select(i => i.InitData)), App.GameSessionId.Value);
            var sysResult = await _gameService.SaveSystemSettings(_systemSettingsVm.SystemSettings, App.GameSessionId.Value);

            if (!settingResult.IsSuccess || !sysResult.IsSuccess)
                await _notifyService.ShowNotification("Ошибка", TimeSpan.FromSeconds(1.5));

            var result = await _gameService.StartGame(App.GameSessionId.Value, _systemSettingsVm.SystemSettings, mode);

            if (result.IsSuccess)
            {
                _clientGameTimer.SetTime(TimeSpan.FromMinutes(_systemSettingsVm.SystemSettings.GameTime.Value));
                await QueryGameState();
                await ShowGameResultAsync();
            }
            else
            {
                await _notifyService.ShowNotification(result.ErrorMessage, TimeSpan.FromSeconds(1.5));
            }
        }


        private async Task StopGameHandler()
        {
            var result = await _gameService.StopGame(App.GameSessionId.Value);
            if (result)
            {
                await QueryGameState();
            }
        }
        private async Task ContinueGameHandler()
        {
            var result = await _gameService.ContinueGame(App.GameSessionId.Value);
            if (result)
            {
                await QueryGameState();
            }
        }

        private async Task ResetGameHandler()
        {
            var result = await _gameService.ResetGame(App.GameSessionId.Value);
            if (result)
            {
                _clientGameTimer.Stop();
                _clientGameTimer.SetTime(TimeSpan.FromMinutes(_systemSettingsVm.SystemSettings.GameTime.Value));
                _gameTimerVm.UpdateView(TimeSpan.FromMinutes(_systemSettingsVm.SystemSettings.GameTime.Value));
                await QueryGameState();
            }

        }
        private async void UnloadWordHandler()
        {
            var request = new SaveFileDialogRequest { Filter = "Document (.doc)|*.doc", DefaultFileName = $"{SelectedMistakeReport.MemberName}. Отчет по ошибкам" };
            var result = DialogService.SaveFile(request).Result;

            if (!result)
                return;

            await Task.Run(() =>
            {
                var config = new WordFormat.WordConfig { Visible = false, SavePath = result.FileName, CloseAfterDone = true };
                var builder = new WordFormat.WordBuilder(config);
                var clrDirector = new MistakesReportClrDirector(SelectedMistakeReport.Report);
                clrDirector.Serialize(builder);
            });


            //await _gameService.UnloadMistakeReportAsWord(result.FileName, SelectedMistakeReport.Report);
        }

        #endregion
    }
}

