using System;
using System.Linq;
using GalaSoft.MvvmLight;
using Imsat.Services;
using System.Windows.Input;
using GalaSoft.MvvmLight.Command;
using System.Threading.Tasks;
using Imsat.Game.WpfPresentation.ViewModel.Settings;
using Imsat.Game.WpfPresentation.Services.Interfaces;
using Imsat.Game.WpfPresentation.Settings;
using Imsat.Game.WpfPresentation.Services;
using Imsat.Game.WpfPresentation.Auth;



namespace Imsat.Game.WpfPresentation.ViewModel
{
    public class MainViewModel : ViewModelBase, IInitNotifyService
    {
        private readonly StartupSettings _startupSettings;
        private readonly SystemSettingsVM _systemSettingsVm;
        private readonly Func<RulesCatalogViewModel> _getRulesCatalog;
        private readonly MembersSettingsVM _membersSettingsVm;
        private readonly EditorHttpService _editorHttpService;
        private readonly AuthManager_ACF _authManager;
        private readonly TokenStorage _tokenStorage;
        private readonly GameHttpService _gameService;

        public bool IsDebug { get; set; }
        public GameModelVM GameStatisticsVM { set; get; }
        public KeyInputController KeyInput { get; set; } = new KeyInputController();

        public bool IsLoading { get; set; }
        public ICommand CmdOpenFile { get; set; }
        public ICommand CmdOpenDirectory { get; set; }
        public ICommand CmdCleanMembers { get; set; }
        public ICommand CmdLoadFromBase { get; set; }
        public ICommand CmdShowElementSettings { get; set; }

        public ICommand CmdShowSystemSettings { get; set; }
        public ICommand CmdCalculateGameResult { get; set; }
        public ICommand CmdUpdateData { get; set; }
        public ICommand CmdEditOrderRules { get; }
        public ICommand CmdTestServer { get; }

        private IPopupNotifyService _notifyService;
        public string Version { get; set; }

        public MainViewModel(GameHttpService gameService, GameModelVM gameModelVM, StartupSettings startupSettings, SystemSettingsVM systemSettingsVm,
            Func<RulesCatalogViewModel> getRulesCatalog, MembersSettingsVM membersSettingsVm, EditorHttpService editorHttpService, AuthManager_ACF authManager,
            TokenStorage tokenStorage)
        {
            _startupSettings = startupSettings;
            _systemSettingsVm = systemSettingsVm;
            _getRulesCatalog = getRulesCatalog;
            _membersSettingsVm = membersSettingsVm;
            _editorHttpService = editorHttpService;
            _authManager = authManager;
            _tokenStorage = tokenStorage;
            _gameService = gameService;

            GameStatisticsVM = gameModelVM;

            //CmdOpenFile = new RelayCommand(OpenFileHandler);
            //CmdOpenDirectory = new RelayCommand(OpenDirectoryHandler);
            CmdCalculateGameResult = new RelayCommand(GetGameResultHandlerAsync);
            CmdCleanMembers = new RelayCommand(CleanMembersHandler);
            CmdLoadFromBase = new RelayCommand(ShowVtdLoadingWindowHandler);
            CmdShowElementSettings = new RelayCommand(ShowElementsSettingsHandlerAsync);
            CmdUpdateData = new RelayCommand(GetGameResultHandlerAsync);
            CmdShowSystemSettings = new RelayCommand(ShowSystemSettingsHandler);
            CmdTestServer = new RelayCommand(TestServerHandler);
            CmdEditOrderRules = CommandFactory.CreateCommand(async () => await DisplayDialogService.ShowModalPresentation(_getRulesCatalog()));
            Version = _startupSettings.AppSettings.Version;
            IsDebug = startupSettings.Cmd.IsDebug;
        }



        private async void TestServerHandler()
        {
            await _authManager.ChecktValidTokenAsync();
            var values =  await _editorHttpService.GetGroupUsers(_tokenStorage.AccessToken);
        }

        private async void ShowSystemSettingsHandler()
        {
            await DisplayDialogService.ShowModalPresentation(_systemSettingsVm);
        }

        private async void ShowElementsSettingsHandlerAsync()
        {
            await _membersSettingsVm.BuildInitData();
            await DisplayDialogService.ShowModalPresentation(_membersSettingsVm);
        }


        private async void ShowVtdLoadingWindowHandler() //for debug
        {
            var vtdLoadingVm = new VtdLoadingVM(_startupSettings.Cmd.VtdPages);
            var result = await DisplayDialogService.ShowModalPresentation(vtdLoadingVm);
            if ((bool)result)
            {
                _startupSettings.Cmd.VtdPages.Clear();
                foreach (var pageId in vtdLoadingVm.VdtPages)
                    _startupSettings.Cmd.VtdPages.Add(pageId);
            }
        }

        private async void GetGameResultHandlerAsync()
        {
            await GameStatisticsVM.ShowGameResultAsync();

            var apiCountResult = await _gameService.GetMembers(App.GameSessionId.Value);
            if (apiCountResult.IsSuccess && !apiCountResult.Value.Any())
                await _notifyService.ShowNotification("В программу не передано ни одного листа", TimeSpan.FromSeconds(6));
        }

        private async void CleanMembersHandler() //for debug
        {
            await _gameService.ClearMembers(App.GameSessionId.Value);
        }


        public void Init(IPopupNotifyService notifyService)
        {
            _notifyService = notifyService;
        }
    }
}
