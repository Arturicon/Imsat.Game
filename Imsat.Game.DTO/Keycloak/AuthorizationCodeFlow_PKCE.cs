using Imsat.Vtd.NodeJsNative.Stuff;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;

namespace Imsat.Web.Keycloak
{
    /// <summary>
    /// Для работа напрямую клиент-keycloak c доп PKCE защитой от перехвата authorization code
    /// </summary>
    public class AuthorizationCodeFlow_PKCE : AuthorizationCodeFlow
    {
        private readonly string _codeVerifier;
        public AuthorizationCodeFlow_PKCE(HttpClient httpClient, KeycloakConfiguration configuration) : base(httpClient, configuration)
        {
            _codeVerifier = GenerateCodeVerifier();
        }

        public override ApiCallResult<string> GetLoginUrl(string redirectUri = "http://localhost:8484/callback")
        {
            try
            {
                redirectUri = "ru.sintez-at.czt://";
                var codeChallenge = GenerateCodeChallenge(_codeVerifier);
                var url = base.GetLoginUrl(redirectUri).Value;
                url += $"&code_challenge={codeChallenge}" +      //PKCE challenge
                          $"&code_challenge_method=S256";
                return ApiCallResult.CreateSuccess(url);
            }
            catch(Exception ex)
            {
                return ApiCallResult.CreateError<string>(ex.Message);
            }
        }

        protected override Dictionary<string, string> GetFormForTokenExchange(string code, string redirectIri)
        {
            var form = base.GetFormForTokenExchange(code, redirectIri);
            form["code_verifier"] = _codeVerifier;
            return form;
        }


        /// <summary>
        /// Генерация code_verifier (RFC 7639)
        /// </summary>
        /// <returns></returns>
        private string GenerateCodeVerifier()
        {
            // 32 байта = 256 бит, кодируем в Base64Url -> ~43 символа
            var randomBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }
            return Base64UrlEncode(randomBytes);
        }

        /// <summary>
        /// Генерация code_challenge из verifier (S256 метод)
        /// </summary>
        /// <param name="codeVerifier"></param>
        /// <returns></returns>
        private string GenerateCodeChallenge(string codeVerifier)
        {
            using (var sha256 = SHA256.Create())
            {
                var verifierBytes = Encoding.ASCII.GetBytes(codeVerifier);
                var challengeBytes = sha256.ComputeHash(verifierBytes);
                return Base64UrlEncode(challengeBytes);
            }
        }
        private string Base64UrlEncode(byte[] bytes)
        {
            var base64 = Convert.ToBase64String(bytes);
            return base64
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=');
        }
    }


   
}

