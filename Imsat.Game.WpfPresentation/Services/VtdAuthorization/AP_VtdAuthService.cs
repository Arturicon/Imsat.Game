using Imsat.Game.WpfPresentation.Settings;
using Imsat.Services.CustomCards;
using Imsat.Services;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Imsat.Game.WpfPresentation.Services.VtdAuthorization
{
    class AP_VtdAuthService : IVtdAuthService
    {

        private readonly GameHttpService _gameHttpService;

        public AP_VtdAuthService(GameHttpService gameHttpService)
        { 
            _gameHttpService = gameHttpService;
        }

        public async Task<bool> InitializeAndAuthorizeVtdApi(CmdStartupSettings startupSettings)
        {
            {
#if CLOUD
            startupSettings.ConnectInfo.Address = "http://109.188.133.3";
#endif
                for (int i = 0; i < 5; i++)
                {
                    var result = await _gameHttpService.InitializeAndAuthorizeVtdApi(startupSettings);
                    if (result)
                        return true;
                    MessageBox.Show($"Try {i} failed.");
                    await Task.Delay(TimeSpan.FromMilliseconds(300));
                }
                return false;
            }
        }

        public bool RefineStartupSettingsFromUser(CmdStartupSettings startupSettings)
        {
            var ccBuilder = CustomCardViewModel.CreateBuilder();
            var connectionOk = true;
            if (string.IsNullOrEmpty(startupSettings.ConnectInfo.Address)
                || startupSettings.ConnectInfo.Port == 0)
            {
                connectionOk = false;
                ccBuilder
                    .AddSeparator("Адрес сервера")
                    .AddStringProperty("", startupSettings.ConnectInfo.Address, x => startupSettings.ConnectInfo.Address = x, ConditionType.NoEmpty, "Введите адрес сервера")
                    .AddSeparator("Порт")
                    .AddIntProperty("", startupSettings.ConnectInfo.Port == 0 ? null : (int?)startupSettings.ConnectInfo.Port, x => startupSettings.ConnectInfo.Port = x.Value, ConditionType.NoEmpty, "Введите порт сервера");
            }
            if (string.IsNullOrEmpty(startupSettings.VtdToken) && (string.IsNullOrEmpty(startupSettings.Login) || string.IsNullOrEmpty(startupSettings.Password)))
            {
                connectionOk = false;
                ccBuilder
                    .AddSeparator("Логин")
                    .AddStringProperty("", startupSettings.Login, x => startupSettings.Login = x, ConditionType.NoEmpty, "Введите логин")
                    .AddSeparator("Пароль")
                    .AddSecureProperty("", x => startupSettings.Password = x.UnSecure(), ConditionType.NoEmpty, "Введите пароль");
            }
            if (connectionOk) return true;

            var ccVm = ccBuilder.SetOkButtonText("Подключиться")
            .SetCancelButtonText("Отмена")
            .Build();


            return true == DialogService.CustomCards.Current.ShowDialog(ccVm, "Настройки подключения", 400, 400);
        }
    }
}
