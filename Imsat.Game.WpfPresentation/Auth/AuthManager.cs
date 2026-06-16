using IdentityModel.Client;
using IdentityModel.OidcClient;
using IdentityModel.OidcClient.Browser;
using IdentityModel.OidcClient.DPoP;
using log4net;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using Wpf;

namespace Imsat.Game.WpfPresentation.Auth
{
    internal class AuthManager
    {
        private HttpClient _apiClient;
        private OidcClient _oidcClient;
        private AuthorizeState _state;

        private static AuthManager _instance;
        public static AuthManager Instance => _instance ?? (_instance= new AuthManager());

        private AuthManager()
        {

        }
        public class OidcStartup
        {
            public OidcStartup(string authority, string clientId, string scope)
            {
                Authority = authority;
                ClientId = clientId;
                Scope = scope;
            }

            public string Authority {  get; set; }
            public string ClientId { get; set; }
            public string Scope { get; set; }
        }
        public static OidcStartup OidcOptions { get; } = new OidcStartup(
        "https://keycloak.rd.cloud.blackreign.io/auth/realms/asubim",
        "frontend-ekptd",
        "openid profile email"
    );
        public HttpClient ApiClient => _apiClient;

        public const string CustomUriScheme = "ru.sintez-at.czt";
        public readonly string _signinCallback = $"{CustomUriScheme}://signin/";
        public readonly string _signoutCallback = $"{CustomUriScheme}://signout/";
        //public readonly string _signinCallback = $"http://localhost:5173/signin";
        //public readonly string _signoutCallback = $"http://localhost:5173/signout";

        public const string Api = "https://vtd-web-manager.8bridge.org:443";


        public async Task Login()
        {
            InitializeOidcClient();
            var result = await _oidcClient.LoginBrowser();
            await ValidateAccessToken(result.AccessToken);
            InitializeApiClient(result);
        }

        public void InitializeApiClient(string proofKey, string refreshToken)
        {
            // Use saved refresh token
            var handler = _oidcClient.CreateDPoPHandler(proofKey, refreshToken);

            _apiClient = new HttpClient(handler)
            {
                BaseAddress = new Uri(Api)
            };
        }
        public void InitializeOidcClient()
        {
            // Configure OidcClient and prepare a login request
            var options = new OidcClientOptions()
            {
                Authority = OidcOptions.Authority,
                ClientId = OidcOptions.ClientId,
                Scope = OidcOptions.Scope,
                RedirectUri = _signinCallback,
                PostLogoutRedirectUri = _signoutCallback,
                DisablePushedAuthorization = true,
            };

            _oidcClient = new OidcClient(options);
        }


        public async Task SendCallbackToMainProcess(string callbackUrl)
        {
            if (callbackUrl.StartsWith(_signinCallback))
            {
                var response = new AuthorizeResponse(callbackUrl);
                if (!string.IsNullOrWhiteSpace(response.State))
                {
                    var callbackManager = new PipeCallbackManager(response.State);
                    await callbackManager.RunClient(callbackUrl);
                }
            }
            else if (callbackUrl.StartsWith(_signoutCallback))
            {
                string? pipeName = null;
                var q = QueryHelpers.ParseQuery(new Uri(callbackUrl).Query);
                if (q.TryGetValue("state", out var state))
                    pipeName = state;
                //pipeName = Session.Get()?.Claims?.FirstOrDefault(c => c.Type == "sid")?.Value;

                if (null != pipeName)
                {
                    var callbackManager = new PipeCallbackManager(pipeName);
                    await callbackManager.RunClient(callbackUrl);
                }
            }
        }
        private void InitializeApiClient(LoginResult result)
        {
            //result.RefreshTokenHandler.InnerHandler = new LoggingHandler(result.RefreshTokenHandler.InnerHandler, LogManager.GetLogger("HttpClient"));
            _apiClient = new HttpClient(result.RefreshTokenHandler)
            {

            };
        }



        private async Task<bool> ValidateAccessToken(string token)
        {
            //https://auth0.com/blog/how-to-validate-jwt-dotnet/#Validate-a-JWT--By-Hand        
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = "https://keycloak.rd.cloud.blackreign.io/auth/realms/asubim",
                ValidateAudience = true,
                ValidAudiences = new[] { "ekptd-kc-proxy" },
                ValidAudience = "ekptd-kc-proxy",
                ValidateIssuerSigningKey = false,
                //IssuerSigningKeys = signingKeys,
                ValidateLifetime = true,
                SignatureValidator = (t, opt) => new JsonWebToken(t) //https://stackoverflow.com/questions/60635967/idx10500-signature-validation-failed-no-security-keys-were-provided-to-validat

            };
            //https://stackoverflow.com/questions/78831712/idx10206-unable-to-validate-audience-the-audiences-parameter-is-empty
            //https://learn.microsoft.com/en-us/dotnet/core/compatibility/aspnet-core/8.0/securitytoken-events

            //var tokenHandler = new JwtSecurityTokenHandler();
            //tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);
            //var jwt = (JwtSecurityToken)validatedToken;
            var tokenHandler = new JsonWebTokenHandler();
            //var decrypt = tokenHandler.DecryptToken(new JsonWebToken(token), validationParameters);
            var result = await tokenHandler.ValidateTokenAsync(token, validationParameters);
            return result.IsValid;

        }
    }




     
}
