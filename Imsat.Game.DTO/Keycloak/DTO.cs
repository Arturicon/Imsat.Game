using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Imsat.Web.Keycloak
{
    // Комбинированный объект для использования в приложении
    public class KeycloakConfiguration
    {
        // Статические настройки
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string Realm { get; set; }
        public string Audience { get; set; }
        public bool RequireHttps { get; set; }
        public string Metadata {  get; set; }

        // Динамические настройки (от keycloak)
        public string AuthorizationEndpoint { get; set; }
        public string TokenEndpoint { get; set; }
        public string UserInfoEndpoint { get; set; }
        public string JwksUri { get; set; }
        public string RevocationEndpoint { get; set; }
        public string EndSessionEndpoint { get; set; }
        public List<string> CodeChallengeMethodsSupported { get; set; }

        // Вспомогательные свойства
        public string Authority { get; set; }
        public string BaseAddress { get; set; }

        public bool SupportsPkce => CodeChallengeMethodsSupported?.Contains("S256") == true;
    }
    public class KeycloakSettings
    {
        public string ClientId { get; set; } = "";
        public string ClientSecret { get; set; } = "";
        public string Realm { get; set; } = "";
        private bool _requireHttps = false;
        public bool RequireHttps { get => _requireHttps; set => _requireHttps = value; }
        private string _audience = "";
        public string Audience
        {
            get => _audience;
            set => _audience = value;
        }

        private string _baseAddress = "";
        public string BaseAddress
        {
            get => _baseAddress;
            set
            {
                if (!string.IsNullOrEmpty(value))
                    value = value.TrimEnd('/');
                _baseAddress = value;
            }
        }
        private bool IsReturnOriginalValue(string value)
            => !string.IsNullOrEmpty(value) || string.IsNullOrEmpty(BaseAddress) || string.IsNullOrEmpty(Realm);

        private string _authority;
        public string Authority
        {
            get => IsReturnOriginalValue(_authority) ? _authority : $"{BaseAddress}/auth/realms/{Realm}";
            set => _authority = value;
        }
        private string _metadata;
        public string Metadata
        {
            get => IsReturnOriginalValue(_metadata) ? _metadata : $"{BaseAddress}/auth/realms/{Realm}/.well-known/openid-configuration";
            set => _metadata = value;
        }
        private string _tokenEndpoint = "";
        public string TokenEndpoint
        {
            get => IsReturnOriginalValue(_tokenEndpoint) ? _tokenEndpoint : $"{BaseAddress}/auth/realms/{Realm}/protocol/openid-connect/token";
            set => _tokenEndpoint = value;
        }

        public string[] Scope { get; set; } = new string[0];
        //public OpenIdConfig Config => _config; 

        //private OpenIdConfig _config;
        
        //public void AddWellKnownConfigs(OpenIdConfig configs)
        //{
        //    _config = configs;
        //    _tokenEndpoint = configs.TokenEndpoint;
        //    _authority = configs.Issuer;
        //    var uri = new Uri(configs.Issuer);
        //    _baseAddress = $"{uri.Scheme}://{uri.Authority}";
        //    Scope = configs.ScopesSupported.ToArray();
        //}
    }

    /// <summary>
    /// .well-known/openid-configuration
    /// </summary>
    public class OpenIdConfig
    {
        [JsonPropertyName("issuer")]
        public string Issuer { get; set; }

        [JsonPropertyName("authorization_endpoint")]
        public string AuthorizationEndpoint { get; set; }

        [JsonPropertyName("token_endpoint")]
        public string TokenEndpoint { get; set; }

        [JsonPropertyName("userinfo_endpoint")]
        public string UserInfoEndpoint { get; set; }

        [JsonPropertyName("jwks_uri")]
        public string JwksUri { get; set; }

        [JsonPropertyName("revocation_endpoint")]
        public string RevocationEndpoint { get; set; }

        [JsonPropertyName("code_challenge_methods_supported")]
        public List<string> CodeChallengeMethodsSupported { get; set; }

        [JsonPropertyName("response_types_supported")]
        public List<string> ResponseTypesSupported { get; set; }

        [JsonPropertyName("scopes_supported")]
        public List<string> ScopesSupported { get; set; }
    }

    public class UmaTicketResponse
    {
        [JsonPropertyName("upgraded")]
        public bool Upgraded { get; set; }

        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("refresh_expires_in")]
        public int RefreshExpiresIn { get; set; }

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; }

        [JsonPropertyName("not-before-policy")]
        public long NotBeforePolicy { get; set; }
    }
    public class KeycloakTokenResponse
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("refresh_expires_in")]
        public int RefreshExpiresIn { get; set; }

        [JsonPropertyName("refresh_token")]
        public string RefreshToken { get; set; }

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; }

        [JsonPropertyName("id_token")]
        public string IdToken { get; set; }

        [JsonPropertyName("not-before-policy")]
        public int NotBeforePolicy { get; set; }

        [JsonPropertyName("session_state")]
        public string SessionState { get; set; }

        [JsonPropertyName("scope")]
        public string Scope { get; set; }
    }
    public class TokenResponse
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }
        [JsonPropertyName("refresh_token")]
        public string RefreshToken { get; set; }
        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; } //время жизни в секундах
        [JsonPropertyName("token_type")]
        public string TokenType { get; set; }
    }
    public class UserDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("createdTimestamp")]
        public long CreatedTimestamp { get; set; }

        [JsonPropertyName("username")]
        public string Username { get; set; }

        [JsonPropertyName("enabled")]
        public bool Enabled { get; set; }

        [JsonPropertyName("totp")]
        public bool Totp { get; set; }

        [JsonPropertyName("emailVerified")]
        public bool EmailVerified { get; set; }

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("attributes")]
        public IReadOnlyDictionary<string, IReadOnlyCollection<string>> Attributes { get; set; }

        [JsonPropertyName("groups")]
        public IReadOnlyCollection<ShortGroupDescriptionDto> Groups { get; set; }

        [JsonPropertyName("realmRoles")]
        public IReadOnlyCollection<string> RealmRoles { get; set; }
    }
    public class ShortGroupDescriptionDto
    {
        [JsonPropertyName("id")] public string Id { get; set; }
        [JsonPropertyName("name")] public string Name { get; set; }
        [JsonPropertyName("path")] public string Path { get; set; }
    }
}
