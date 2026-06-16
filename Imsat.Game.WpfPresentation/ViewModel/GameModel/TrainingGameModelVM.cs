using System;
using Imsat.Game.WpfPresentation.ViewModel.Reports;
using Imsat.Game.WpfPresentation.ViewModel.Settings;
using System.Threading.Tasks;
using Imsat.Game.WpfPresentation.ViewModel.Reports.Summary;
using Imsat.Game.DTO.Types;
using System.Windows;
using Imsat.Game.WpfPresentation.Settings;
using Imsat.Game.WpfPresentation.Media;
using Imsat.Game.WpfPresentation.Services;
using System.IO;
using System.Xml.Linq;
using System.Linq;
using Imsat.Game.WpfPresentation.UngredModule;
using Ungred;
using Imsat.Com.UngredForDummies;
using GalaSoft.MvvmLight.Command;
using Imsat.Game.DTO;
using Imsat.Game.WpfPresentation.Services.Interfaces;
using Imsat.Vtd.NodeJsNative.Stuff;

namespace Imsat.Game.WpfPresentation.ViewModel
{
    public class TrainingGameModelVM : GameModelVM
    {
        private readonly AtomWriter _atomWriter;
        private readonly CommonHttpClient _commonService;
        private readonly UngredController _ungredManager;
        private string _templateSavePath;
        public TrainingGameModelVM(GameHttpService gameService, ReportParamVM reportParamVM, ReportParamVM reportNewParamVm, ReportRankingVM reportRankingVM,
            ReportSummaryVM reportSummaryVm, GameTimerVM gameTimerVm, UpdateTimer updateTimer, SystemSettingsVM systemSettingsVm, CmdStartupSettings startupSettings,
            ClientGameTimer clientGameTimer, MembersSettingsVM membersSettingsVm, MediaManager mediaManager, UngredController ungredManager, AtomWriter atomWriter,
            CommonHttpClient commonService) :
            base(gameService, reportParamVM, reportNewParamVm, reportRankingVM, reportSummaryVm, gameTimerVm, updateTimer, systemSettingsVm, startupSettings,
                clientGameTimer, membersSettingsVm, mediaManager)
        {
            _ungredManager = ungredManager;
            _atomWriter = atomWriter;
            _commonService = commonService;
            
            _ungredManager.OnSave += UpdateData;
            _ungredManager.OnClose += (ung) => _atomWriter.Clear();
            Application.Current.Exit += (s, e) => _atomWriter.Clear();

            CmdStartGame = new RelayCommand(() => GameControlHandler(() => StartGameHandler(GameMode.Training)));
            _templateSavePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GameCZT");
            Directory.CreateDirectory(_templateSavePath);
        }

        public override async Task<bool> Run()
        {
            if (!await GetTemplateFileFromServer() || string.IsNullOrEmpty(_startupSettings.FilePath))
                return false;

            _atomWriter.Write();
            _ungredManager.StartUngred(_startupSettings.FilePath);
            _ungredManager.ObserveUngred();

            return await base.Run();
        }

        private async Task<bool> GetTemplateFileFromServer()
        {
            var fileResult = await _commonService.GetTemplateFile(_startupSettings.TepmlateId);
            if (!fileResult.IsSuccess)
            {
                await _notifyService.ShowNotification("Неудалось получить файл с сервера", TimeSpan.FromSeconds(1.5));
                return false;
            }
            _startupSettings.FilePath = Path.Combine(_templateSavePath, $"{Path.GetFileNameWithoutExtension(fileResult.Value.Name)}.udx");

            var buffer = new byte[fileResult.Value.Length];
            await fileResult.Value.Stream.ReadAsync(buffer, 0, (int)fileResult.Value.Length);
            File.WriteAllBytes(_startupSettings.FilePath, buffer);

            return true;
        }

        public override async Task<bool> CreateGame()
        {
            try
            {
                if (string.IsNullOrEmpty(_startupSettings.FilePath))
                    return false;
                _gameTimerVm.UpdateView(TimeSpan.FromMinutes(_systemSettingsVm.SystemSettings.GameTime.Value));
                var file = File.ReadAllBytes(_startupSettings.FilePath);
                var createResult = await _gameService.CreateTrainingGame(Path.GetFileNameWithoutExtension(_startupSettings.FilePath), file, _systemSettingsVm.SystemSettings);

                if (!createResult.IsSuccess)
                {
                    MessageBox.Show(createResult.ErrorMessage);
                    return false;
                }
                App.GameSessionId.Value = createResult.Value.Id;
                foreach (var member in createResult.Value.Members)
                {
                    FileMemberHelper.Save(member.Name, member.Data);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        private async void UpdateData(UngredDocument uDoc)
        {
            var memberName = Path.GetFileNameWithoutExtension(uDoc.Name);
            using var stream = uDoc.GetStream(OutputFormat.Xml);
            var data = new byte[stream.Length];
            stream.Read(data, 0, data.Length);

            var result = await _gameService.GetCalculationResultImmediately(App.GameSessionId.Value, memberName, data);
            if (!result.IsSuccess)
                return;

            lock (_locker)
            {

                Application.Current.Dispatcher.Invoke(() =>
                {
                    BuildParamTable(result.Value.MemberReports);
                    BuildRankingReport(result.Value.MemberReports);
                    BuildMistakeReports(result.Value.MemberReports);
                    BuildDefectiveOperationReports(result.Value.MemberReports);
                    BuildSummaryReport(result.Value.MemberReports);
                    ShowVideoMistakes(result.Value);
                    //_membersSettingsVm.BuildInitData();
                });
                if (!IsPanelVisible)
                    IsPanelVisible = true;
            }
            if (result.Value.Errors.Any())
                await ShowMessage(result.Value.Errors);
        }

    }
}

