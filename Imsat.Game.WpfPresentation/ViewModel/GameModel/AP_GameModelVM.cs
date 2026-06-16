using System;
using Imsat.Game.WpfPresentation.ViewModel.Reports;
using System.Linq;
using Imsat.Game.WpfPresentation.ViewModel.Settings;
using System.Threading.Tasks;
using Imsat.Game.WpfPresentation.ViewModel.Reports.Summary;
using Imsat.Game.WpfPresentation.Services.Interfaces;
using Imsat.Game.DTO.Types;
using System.Windows;
using Imsat.Game.WpfPresentation.Settings;
using Imsat.Game.WpfPresentation.Media;
using Imsat.Game.WpfPresentation.Services;
using GalaSoft.MvvmLight.Command;
using Imsat.Game.DTO;

namespace Imsat.Game.WpfPresentation.ViewModel
{
    public class AP_GameModelVM : GameModelVM
    {
        public AP_GameModelVM(GameHttpService gameService, ReportParamVM reportParamVM, ReportParamVM reportNewParamVm, ReportRankingVM reportRankingVM,
            ReportSummaryVM reportSummaryVm, GameTimerVM gameTimerVm, UpdateTimer updateTimer, SystemSettingsVM systemSettingsVm, CmdStartupSettings startupSettings,
            ClientGameTimer clientGameTimer, MembersSettingsVM membersSettingsVm, MediaManager mediaManager) :
            base(gameService, reportParamVM, reportNewParamVm, reportRankingVM, reportSummaryVm, gameTimerVm, updateTimer, systemSettingsVm, startupSettings,
                clientGameTimer, membersSettingsVm, mediaManager)
        {
            CmdStartGame = new RelayCommand(() => GameControlHandler(() => StartGameHandler(GameMode.AdminPanel)));
        }

        public override async Task<bool> CreateGame()
        {
            try
            {
                _gameTimerVm.UpdateView(TimeSpan.FromMinutes(_systemSettingsVm.SystemSettings.GameTime.Value));
                var createResult = await _gameService.CreateGameSession(_startupSettings.GameId);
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
    }
}

