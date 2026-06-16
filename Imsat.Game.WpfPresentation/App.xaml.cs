//#define CLOUD
#define REMOTE
using Imsat.Cmd;
using Imsat.Com;
using Imsat.Game.DTO;
using Imsat.Game.DTO.Api;
using Imsat.Game.DTO.Types;
using Imsat.Game.Keycloak;
using Imsat.Game.WpfPresentation.Auth;
using Imsat.Game.WpfPresentation.Media;
using Imsat.Game.WpfPresentation.NewLogic;
using Imsat.Game.WpfPresentation.Services;
using Imsat.Game.WpfPresentation.Services.Interfaces;
using Imsat.Game.WpfPresentation.Services.VtdAuthorization;
using Imsat.Game.WpfPresentation.Settings;
using Imsat.Game.WpfPresentation.UngredModule;
using Imsat.Game.WpfPresentation.View;
using Imsat.Game.WpfPresentation.ViewModel;
using Imsat.Game.WpfPresentation.ViewModel.Media;
using Imsat.Game.WpfPresentation.ViewModel.Reports;
using Imsat.Game.WpfPresentation.ViewModel.Reports.Summary;
using Imsat.Game.WpfPresentation.ViewModel.Settings;
using Imsat.Services;
using Imsat.Services.CustomCards;
using Imsat.Vtd.NodeJsNative.Stuff;
using Imsat.Web.Keycloak;
using Imsat.Wpf.Converters;
using MahApps.Metro.Controls;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Mime;
using System.Reflection;
using System.Security.Policy;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;
using System.Xml.Linq;


namespace Imsat.Game.WpfPresentation
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static ObservableValue<int> GameSessionId { get; set; } = new ObservableValue<int>(-1);
        public static IHost AppHost { get; private set; }
        static App()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
        }

#if CLOUD
        private const string WebHostPath = "https://i-game.8bridge.org";
#else
        private const string WebHostPath = "http://localhost:5174";
#endif
        public const string CustomUriScheme = "ru.sintez-at.czt";

        private StartupSettings _startupSettings;
        protected async override void OnStartup(StartupEventArgs e)
        {
            await NewOnStartup(e);
        }
        /// <summary>
        /// Логика для получения файла с сервера и обновления его за счет подписки на событие сохранения в Ungred
        /// </summary>
        /// <returns></returns>
        private async Task NewOnStartup(StartupEventArgs e)
        {
            AppController.WriteArgs(e.Args);
            try
            {
                SetExeForLaunchFromBrowser();
                _startupSettings = SettingReader.DefineStartSettings(e);
                base.OnStartup(e);
                var builder = Host.CreateDefaultBuilder().ConfigureServices(services =>
                {
                    services.AddSingleton<AtomWriter>();
                    services.AddSingleton<UngredController>();
                    services.AddSingleton<UngredModManager>();
                    services.AddSingleton<AppController>();
                    services.AddSingleton<NewGameHttpService>();

                    var httpClient = new HttpClient
                    {
                        BaseAddress = new Uri($"{WebHostPath}/api/"),
                        Timeout = TimeSpan.FromMinutes(10)
                    };
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    services.AddSingleton(httpClient);
                    services.AddSingleton(_startupSettings);
                });
                AppHost = builder.Build();
                var authManager = AppHost.Services.GetRequiredService<AppController>();
                await authManager.OpenAndSubcribeToUngred();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private async Task<bool> OldLogic(StartupEventArgs e)
        {
            //MessageBox.Show($"start: {string.Join(" ", e.Args)}");
            _startupSettings = SettingReader.DefineStartSettings(e);
            //switch (_startupSettings.Cmd.Mode)
            //{
            //    case GameMode.SignIn:
            //        await AuthManager.Instance.SendCallbackToMainProcess(e.Args[1]);
            //        Shutdown();
            //        return;
            //    case GameMode.UngredObserver:
            //        if (new PipeCmdArgsServer("ImsatGame_PipeUngredObserver", () => Dispatcher).TryRedirectToPipe(e.Args))
            //        {
            //            Shutdown();
            //            return;
            //        }
            //        else
            //        {
            //            new PipeCmdArgsServer("ImsatGame_PipeUngredObserver", () => Current.Dispatcher).StartServer(async args =>
            //            {
            //                //DefineStartSettings(e);
            //                await UngredModLogic();
            //            });
            //            await AuthManager.Instance.Login(); //TODO make it late, too difficult
            //        }
            //        break;
            //    case GameMode.AdminPanel:
            //        if (new PipeCmdArgsServer("ImsatGame_PipeAdminPanel", () => Dispatcher).TryRedirectToPipe(e.Args))
            //        {
            //            Shutdown();
            //            return;
            //        }
            //        else
            //        {
            //            new PipeCmdArgsServer("ImsatGame_PipeAdminPanel", () => Current.Dispatcher).StartServer(async args =>
            //            {

            //            });
            //            //await AuthManager.Instance.Login(); TODO make it late, too difficult
            //        }
            //        break;
            //    default:
            //        MessageBox.Show("Режим игры не выбран");
            //        Shutdown();
            //        return;
            //}
            try
            {
                base.OnStartup(e);
                var builder = Host.CreateDefaultBuilder()
                    .ConfigureServices((services) =>
                    {
                        services.AddImsatServices();
                        services.AddTransient<ReportParamVM>();
                        services.AddSingleton<ReportRankingVM>();
                        services.AddSingleton<ReportSummaryVM>();
                        services.AddSingleton<GameTimerVM>();
                        services.AddSingleton<UpdateTimer>();
                        services.AddTransient<ParamStationResultVM.Factory>();
                        services.AddTransient<SummaryRowVM.Factory>();
                        services.AddSingleton<MediaManager>();
                        services.AddSingleton<SystemSettingsVM>();
                        services.AddSingleton<MembersSettingsVM>();
                        services.AddTransient(_ => AppSettingsViewModel.Instance);
                        services.AddTransient(x => x.GetService<AppSettingsViewModel>()!.Settings);
                        services.AddSingleton<ClientGameTimer>();


                        services.AddSingleton(_startupSettings);
#if REMOTE


                        var httpClient = new HttpClient();
                        httpClient.BaseAddress = new Uri($"{WebHostPath}/api/");
                        httpClient.Timeout = TimeSpan.FromMinutes(10);
                        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        services.AddSingleton(_startupSettings.AppSettings.Keycloak);
                        services.AddSingleton(_startupSettings.Cmd);

                        //httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("adminToken");
                        services.AddSingleton(httpClient);

                        services.AddTransient<GameHttpService>();
                        services.AddSingleton(_startupSettings.AppSettings.Keycloak);
                        services.AddSingleton(_startupSettings.Cmd);
                        //services.AddTransient<AuthorizationCodeFlow_PKCE>();
                        services.AddTransient<CommonHttpClient>();
                        services.AddTransient<EditorHttpService>();
                        services.AddTransient<TokenEncrypter>();
                        services.AddSingleton<TokenStorage>();
                        services.AddSingleton<AuthManager_ACF>();
                        services.AddHttpClient<KeycloakConfigService>();
                        //services.AddScoped(async op =>
                        //{
                        //    var keycloakConfigService = op.GetRequiredService<KeycloakConfigService>();
                        //    var config = await keycloakConfigService.GetConfigurationAsync();
                        //    return config;
                        //});

                        services.AddTransient<IGlobalRulesService, GlobalRulesHttpService>();
#else
                    services.AddScoped<IGameService, GameService>()
                    services.AddTransient<IGlobalRulesService, GlobalRulesLocal>();
#endif

                        services.AddTransient<RulesCatalogViewModel>();
                        services.AddTransient(x => new Func<RulesCatalogViewModel>(() => x.GetService<RulesCatalogViewModel>()));
                    });
                ServicesRegistrator.Register()
                    .RegisterMetroWpfPack(mainWindow: () => DisplayDialogService.LastDialogWindow ?? Current.MainWindow)
                    .MessageServiceAsWindows()
                    //.MessageServiceAsFlyouts(() => ((MainWindow)Current.MainWindow).FlyoutsHost, maxWidth: 400)
                    .UserSelectServiceAsFlyouts(() => ((MainWindow)Current.MainWindow).SelectByUserFlyout)
                    .ProgressService(Imsat.ServicesImpl.ProgressViewModel.ProgressServiceViewModel.Instance)
                    ;
                AppSettingsViewModel.Load();
                //todo change
                DisplayDialogService.Register<VtdLoadingVM, Win_VtdLoading>();
                DisplayDialogService.Register<MembersSettingsVM, Win_MembersElementSettings>();
                DisplayDialogService.Register<SystemSettingsVM, Win_SystemSetttings>();
                DisplayDialogService.Register<VideoMistakeVM, Win_Media>();
                DisplayDialogService.Register<GameModeVM, Win_GameMode>();
                DisplayDialogService.RegisterPage<RulesCatalogViewModel, Page>((w, p, vm) =>
                {
                    p.Content = new RulesView();
                    w.Title = "Редактор правил";
                    w.KeyDown += (s, e) =>
                    {
                        if (e.Key != System.Windows.Input.Key.Escape) return;
                        if (vm.IsEditing) return;
                        w.DialogResult = null;
                        w.Close();
                    };
                    if (w is MetroWindow mw) { mw.IsMinButtonEnabled = false; mw.IsMaxRestoreButtonEnabled = false; }
                    w.Focus();
                });
                builder.ConfigureServices(services =>
                {
                    services.AddSingleton<GameModelVM, AP_GameModelVM>();
                    services.AddSingleton<IVtdAuthService, AP_VtdAuthService>();
                });
                //switch (_startupSettings.Mode)
                //{
                //    case GameMode.AdminPanel:

                //        builder.ConfigureServices(services =>
                //        {
                //            services.AddSingleton<GameModelVM, AP_GameModelVM>();
                //            services.AddSingleton<IVtdAuthService, AP_VtdAuthService>();
                //        });
                //        break;
                //    case GameMode.UngredObserver: //todo
                //        builder.ConfigureServices(services =>
                //        {
                //            services.AddSingleton<AtomWriter>();
                //            services.AddSingleton<UngredController>();
                //            services.AddSingleton<UngredModManager>();

                //        });
                //        break;
                //    case GameMode.Training:
                //        builder.ConfigureServices(services =>
                //        {
                //            services.AddSingleton<AtomWriter>();
                //            services.AddSingleton<UngredController>();
                //            services.AddSingleton<GameModelVM, TrainingGameModelVM>();
                //            services.AddSingleton<IVtdAuthService, TrainingVtdAuthService>();
                //        });
                //        break;
                //    default:
                //        MessageBox.Show("Режим игры не выбран");
                //        Shutdown();
                //        return;
                //}
                AppHost = builder.Build();

                var authManager = AppHost.Services.GetRequiredService<AuthManager_ACF>();
                var loginResult = await authManager.LoginAsync();
                if (!loginResult) return false;

                //var isUngMod = await UngredModLogic();
                //if(isUngMod) return;

                MainWindow = new MainWindow(); //create main window without DataContext Disabling to set it as MainWindow for services
                MainWindow.Show();
                MainWindow.IsEnabled = false;

                //return;
                //var vtdAuthService = AppHost.Services.GetRequiredService<IVtdAuthService>();
                //if (!await vtdAuthService.InitializeAndAuthorizeVtdApi(_startupSettings))
                //{
                //    MessageBox.Show("Ошибка соединения с сервером");
                //    Shutdown();
                //    return;
                //}
                //SetSettingFromCmd(_startupSettings);
                Application.Current.DispatcherUnhandledException += GlobalExeptionHandler;
                MainWindow.IsEnabled = true;
                MainWindow.Focus(); //to keys input work
                var mvm = ActivatorUtilities.CreateInstance<MainViewModel>(AppHost.Services);
                mvm.Init((IPopupNotifyService)MainWindow);
                mvm.GameStatisticsVM.Init((IPopupNotifyService)MainWindow);
                //var result = await mvm.GameStatisticsVM.Run();
                //if (!result)
                //{
                //    Shutdown();
                //}
                MainWindow.DataContext = mvm;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            return true;
        }





        private void SetSettingFromCmd(StartupSettings cmdStartupSettings)
        {
            var system = AppHost.Services.GetRequiredService<SystemSettings>();
            system.CurrentPhase.Value = cmdStartupSettings.Phase;
        }


        private void GlobalExeptionHandler(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show("Произошла непредвиденная ошибка", "Exception Sample", MessageBoxButton.OK, MessageBoxImage.Warning);
            e.Handled = true;
        }


        private void Application_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show($"{e.Exception.Message}", "Exception Sample", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }

        private void SetExeForLaunchFromBrowser()
        {
           if(new CustomPluggableUriProtocolHandler(CustomUriScheme,
        string.Format("\"{0}\\Imsat.Game.WpfPresentation.exe\" \"--callback\" \"%1\"", System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)),
        "ЦЗТ-Игра"
        ).Configure())
            {
                Shutdown();
            }
        }
    }

    static class SettingReader
    {

        /// <summary>
        /// change startupSettings static variable
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        public static StartupSettings DefineStartSettings(StartupEventArgs e) //todo add phase reader and finish cmd
        {
            var appsettings = LoadStartupSettingsFromJson(LocalFile("appsettings.json"));
            var cmdSettings = RefineStartupSettingsFromCmdArgs(e.Args);
            var settings = new StartupSettings
            {
                Cmd = cmdSettings,
                AppSettings = appsettings
            };
            return settings;
        }
        private static FileInfo LocalFile(string relativePath)
        {
            return new FileInfo(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), relativePath));
        }
        private static JsonStarupSettings? LoadStartupSettingsFromJson(FileInfo jsonFile)
        {
            if (!jsonFile.Exists)
                return null;
            var json = Newtonsoft.Json.JsonConvert.DeserializeObject<JsonStarupSettings>(File.ReadAllText(jsonFile.FullName));
            return json;
            //_startupSettings.ConnectInfo.Address = json.BothAddress ?? json.AuthAddress ?? json.DbAddress;
            //_startupSettings.ConnectInfo.Port = json.BothPort ?? json.AuthPort ?? json.DbPort ?? 0;
            //_startupSettings.ConnectInfo.Schema = json.DbSchema;
            //_startupSettings.Version = json.Version;
            //_startupSettings.AtomFlags = json.AtomFlags;
            //_startupSettings.KeycloakSettings = json.Keycloak;
        }



        private static CmdStartupSettings RefineStartupSettingsFromCmdArgs(string[] args)
        {
            var cmd = new CmdStartupSettings();
            CmdArgsFormat.Director.CreateFromArgs(new App.MyCmdBuilder(cmd), args).Construct();
            return cmd;
        }
    }
    
}
