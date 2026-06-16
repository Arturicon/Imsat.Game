using Imsat.Web.Keycloak;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Imsat.Game.Keycloak
{
    public class KeycloakConfigService
    {
        private readonly KeycloakSettings _staticSettings;
        private readonly HttpClient _httpClient;
        private KeycloakConfiguration _cachedConfigs;
        private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);
        public KeycloakConfigService(KeycloakSettings staticSettings, HttpClient httpClient)
        {
            _staticSettings = staticSettings;
            _httpClient = httpClient;
        }

        public async Task<KeycloakConfiguration> GetConfigurationAsync()
        {
            if (_cachedConfigs != null)
                return _cachedConfigs;

            await _lock.WaitAsync();
            try
            {
                _cachedConfigs = await LoadConfigurationAsync();
                return _cachedConfigs;
            }
            finally
            {
                _lock.Release();
            }
        }
        public async Task<KeycloakConfiguration> LoadConfigurationAsync()
        {
            // Загружаем discovery document
            var openConfigs = await _httpClient.GetFromJsonAsync<OpenIdConfig>(_staticSettings.Metadata);

            // Объединяем статику и динамику
            return new KeycloakConfiguration
            {
                // Статические настройки
                ClientId = _staticSettings.ClientId,
                ClientSecret = _staticSettings.ClientSecret,
                Realm = _staticSettings.Realm,
                RequireHttps = _staticSettings.RequireHttps,
                Audience =_staticSettings.Audience,
                Metadata = _staticSettings.Metadata,

                // Динамические настройки
                Authority = openConfigs.Issuer,
                AuthorizationEndpoint = openConfigs.AuthorizationEndpoint,
                TokenEndpoint = openConfigs.TokenEndpoint,
                UserInfoEndpoint = openConfigs.UserInfoEndpoint,
                JwksUri = openConfigs.JwksUri,
                RevocationEndpoint = openConfigs.RevocationEndpoint,
                CodeChallengeMethodsSupported = openConfigs.CodeChallengeMethodsSupported,

                // Вычисляем базовый URL
                BaseAddress = ExtractBaseUrl(openConfigs.Issuer)
            };
        }

        private string ExtractBaseUrl(string issuer)
        {
            var uri = new Uri(issuer);
            return $"{uri.Scheme}://{uri.Authority}";
        }
    }
}
