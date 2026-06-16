using Imsat.Game.Keycloak;
using Imsat.Game.WpfPresentation.Services;
using Imsat.Web.Keycloak;
using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace Imsat.Game.WpfPresentation.Auth
{
    //Алгоритм авторизации c Authorization Code Flow
    //1. Делаем запрос на соcтавление строки для получения кода авторизации
    //2. Отправляем данную строку с адресом колбека Кейклоке
    //3. В ответ получаем форму для заполнения логина и пароля
    //4. После успешного подверждения логина и пароля ловим код авторизации для клоки
    //5. Меняем у клоки код авторизации на аксесс и рефреш токены
    //6. Клиент пользуется аксесс токеном, при этом он сам замеряет время действия токена и когда его срок заканчивается он запрашивает новый 
    public class AuthManager_ACF
    {
        private readonly TokenStorage _tokenStorage;
        private AuthorizationCodeFlow_PKCE _keycloakApi;
        private readonly KeycloakConfigService _configurationService;
        private readonly IHttpClientFactory _httpClientFactory;

        public AuthManager_ACF(TokenStorage tokenStorage,
            KeycloakConfigService configuration,
            IHttpClientFactory httpClientFactory)
        {
            _tokenStorage = tokenStorage;
            _configurationService = configuration;
            _httpClientFactory = httpClientFactory;
        }




        public async Task<bool> LoginAsync()
        {
            try
            {
                var configs = await _configurationService.GetConfigurationAsync();
                _keycloakApi = new AuthorizationCodeFlow_PKCE(_httpClientFactory.CreateClient(), configs);

                var callbackBaseUri = "http://localhost:8484/";
                var redirectUri = $"{callbackBaseUri}callback";
                var loginUrlData = _keycloakApi.GetLoginUrl(redirectUri).Value;

                var listener = new HttpListener();
                listener.Prefixes.Add(callbackBaseUri);
                listener.Start();

                var tcs = new TaskCompletionSource<string>();
                var task = Task.Run(() => ListenForCallback(listener, tcs));

                OpenBrowser(loginUrlData);

                var timeout = Task.Delay(TimeSpan.FromMinutes(1));
                var completed = await Task.WhenAny(tcs.Task, timeout);

                listener.Stop();

                if (completed == timeout)
                {
                    throw new TimeoutException("Login timeout");
                }

                var authorizationCode = await tcs.Task;
                var result = await _keycloakApi.ExchangeCodeForToken(authorizationCode, redirectUri);
                if (!result.IsSuccess)
                    return false;

                _tokenStorage.SaveAccessToken(result.Value.AccessToken, result.Value.ExpiresIn);
                _tokenStorage.SaveRefreshToken(result.Value.RefreshToken);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task ChecktValidTokenAsync()
        {
            if (_tokenStorage.CheckTokenExpiry())
            {
                await RefreshTokenAsync();
            }
        }

        private async Task RefreshTokenAsync()
        {
            try
            {
                var result = await _keycloakApi.RefreshTokenAsync(_tokenStorage.GetRefreshToken());
                if (!result.IsSuccess)
                    throw new Exception(result.ErrorMessage);
                _tokenStorage.SaveAccessToken(result.Value.AccessToken, result.Value.ExpiresIn);
                _tokenStorage.SaveRefreshToken(result.Value.RefreshToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Refresh failed: {ex.Message}");
                throw;
            }
        }

        private async Task ListenForCallback(HttpListener listener, TaskCompletionSource<string> tcs)
        {
            var context = await listener.GetContextAsync();
            var code = context.Request.QueryString["code"];
            //var state = context.Request.QueryString["state"];

            var responseHtml = @"<html>
            <body>
                <h1>Authentication Successful!</h1>
                <p>You can close this window and return to the application.</p>
                <script> window.close();</script>
            </body>
        </html>";

            var buffer = Encoding.UTF8.GetBytes(responseHtml);
            context.Response.ContentType = "text/html";
            context.Response.ContentLength64 = buffer.Length;
            await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            await context.Response.OutputStream.FlushAsync();
            context.Response.Close();

            tcs.SetResult(code);
        }

        private void OpenBrowser(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch
            {
                Process.Start(new ProcessStartInfo("cmd", $"/c start {url}"));
            }
        }

    }


    //class AuthManager_ACF_WithPipe
    //{
    //    public async Task<bool> LoginAsync()
    //    {

    //    }
    //}
}
