using Imsat.Vtd.NodeJsNative.Stuff;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Imsat.Web.Keycloak
{
    //Authorization сode flow - это один из стандартных подходов аунтификации и авторизации.
    //Предполагает первичное получение кода и последующий обмен его на токены.
    //Здесь два подхода. Первый это когда клиент взаимодействует с Keycloak через backend сервер, а второй когда на прямуя (в таком случае использует доп PKCE защита)
    //Алгоритм:
    //1. Сформировать ссылку на Keycloak (указаный вами callback-адрес должен совпадать с тем, что указан в Keycloak у клиента)
    //2. Открывает в браузере и получем форму для заполнения логина и пароля
    //3. Keycloak проверяет данные юзера и если все в порядке на указанный вами callback-адрес отправляет authorization сode по http
    //4. Данный код необходимо поймать прослушивая нужный адрес по http
    //5. Далее этот код вы меняете authorization code на refresh и access token
    //6. Сами замеряем время когда срок access ткоена истекает и с помощью refresh токена обновляем его (при этом обновиться и refresh токен) 

    /// <summary>
    /// Для работа через backend сервер 
    /// </summary>
    public class AuthorizationCodeFlow
    {
        protected readonly HttpClient _httpClient;
        private readonly KeycloakConfiguration _configuration;

        /// <summary>
        /// Работате с переданными жесткими настройками
        /// </summary>
        /// <param name="httpClient"></param>
        public AuthorizationCodeFlow(HttpClient httpClient, KeycloakConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }


        /// <summary>
        /// Формирует адресную строку в ответ на которую Keycloak присылает форму для ввода логина и пароля
        /// </summary>
        /// <param name="authorizationEndpoint">типа authority + /protocol/openid-connect/auth</param>
        /// <param name="clientId"></param>
        /// <param name="redirectUri"></param>
        /// <returns></returns>
        public virtual ApiCallResult<string> GetLoginUrl(
            string redirectUri = "http://localhost:8484/callback")
        {
            if (string.IsNullOrEmpty(_configuration.ClientId) || string.IsNullOrEmpty(_configuration.AuthorizationEndpoint))
                return ApiCallResult.CreateError<string>("Не корректно переданы настройки для Keycloak");
            var loginUrl = $"{_configuration.AuthorizationEndpoint}?" +
                          $"response_type=code&" +
                          $"client_id={_configuration.ClientId}&" +
                          $"redirect_uri={Uri.EscapeDataString(redirectUri)}&" +
                          $"scope=openid profile email";

            return ApiCallResult.CreateSuccess(loginUrl);
        }




        /// <summary>
        /// Меняет authorization code на refresh и access token
        /// </summary>
        /// <param name="code"></param>
        /// <param name="tokenEndpoint">Типа authority + /protocol/openid-connect/token </param>
        /// <returns></returns>
        public async Task<ApiCallResult<KeycloakTokenResponse>> ExchangeCodeForToken(
            string code,
            string riderectUrl)
        {
            try
            {
                FormUrlEncodedContent content = new FormUrlEncodedContent(GetFormForTokenExchange(code, riderectUrl));
                var response = await _httpClient.PostAsync(_configuration.TokenEndpoint, content);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return ApiCallResult.CreateError<KeycloakTokenResponse>(error);
                }
                var result = await response.Content.ReadFromJsonAsync<KeycloakTokenResponse>();
                return ApiCallResult.CreateSuccess(result);
            }
            catch (Exception ex)
            {
                return ApiCallResult.CreateError<KeycloakTokenResponse>(ex.Message);
            }
        }
        /// <summary>
        /// Обновляет refresh и access token с помощью refresh token
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <param name="tokenEndpoint"></param>
        /// <param name="refreshToken"></param>
        /// <returns></returns>
        public async Task<ApiCallResult<KeycloakTokenResponse>> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                var content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    { "grant_type", "refresh_token" },
                    { "refresh_token", refreshToken },
                    { "client_id", _configuration.ClientId },
                    //{ "client_secret", _hardSettings.ClientSecret }
                });

                var response = await _httpClient.PostAsync(_configuration.TokenEndpoint, content);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return ApiCallResult.CreateError<KeycloakTokenResponse>(error);
                }
                var result = await response.Content.ReadFromJsonAsync<KeycloakTokenResponse>();
                return ApiCallResult.CreateSuccess(result);
            }
            catch (Exception ex)
            {
                return ApiCallResult.CreateError<KeycloakTokenResponse>(ex.Message);
            }
        }
        protected virtual Dictionary<string, string> GetFormForTokenExchange(
            string code, 
            string redirectUrl)
        {
            var content = new Dictionary<string, string>
                {
                    { "grant_type", "authorization_code" },
                    { "code", code },
                    //здесь вроде как нужено указать то же что указавали при запросе authorization_code, потому что keycloak там это сравнивает
                    { "redirect_uri", redirectUrl },
                    { "client_id", _configuration.ClientId },
                    //{ "client_secret", _hardSettings.ClientSecret },
                };
            return content;
        }


    }
}

