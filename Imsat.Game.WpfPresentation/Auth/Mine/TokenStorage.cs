using Org.BouncyCastle.Crypto;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;


namespace Imsat.Game.WpfPresentation.Auth
{
    public class TokenStorage
    {
        private readonly TokenEncrypter _tokenEncrypter;
        private string _accessToken = "";
        private DateTime _expiresAt_accessToken;
        private string _encryptedRefreshToken = "";

        public TokenStorage(TokenEncrypter tokenEncrypter)
        {
            _tokenEncrypter = tokenEncrypter;
        }


        public string AccessToken => _accessToken;

        public void SaveAccessToken(string accessToken, int expiresIn)
        {
            _accessToken = accessToken;
            var delayTime = 5; //ну типа пока токен сюда дойдет уже пройдет какое то время
            _expiresAt_accessToken = DateTime.UtcNow.AddSeconds(expiresIn - delayTime);
        }

        public bool CheckTokenExpiry()
        {
            return string.IsNullOrEmpty(_accessToken) || _expiresAt_accessToken >= DateTime.UtcNow;
        }
        public void SaveRefreshToken(string refreshToken)
        {
            _encryptedRefreshToken = _tokenEncrypter.Encrypt(refreshToken);
        }
        public string GetRefreshToken()
        {
            return _tokenEncrypter.Decipher(_encryptedRefreshToken);
        }
    }


    public class TokenEncrypter
    {
        private readonly byte[] _additionalEntropy;
        public TokenEncrypter()
        {
            _additionalEntropy = GetAdditionalEntropy(); ;
        }


        public string Encrypt(string token)
        {
            var data = Encoding.UTF8.GetBytes(token);
            var encrypted = ProtectedData.Protect(data, _additionalEntropy, DataProtectionScope.CurrentUser);
            var base64 = Convert.ToBase64String(encrypted);
            return base64;
        }

        public string Decipher(string encryptedBase64)
        {
            var data = Convert.FromBase64String(encryptedBase64);
            var tokenBytes = ProtectedData.Unprotect(data, _additionalEntropy, DataProtectionScope.CurrentUser);
            var token = Encoding.UTF8.GetString(tokenBytes);
            return token;
        }

        private byte[] GetAdditionalEntropy()
        {
            var buffer = new byte[20];
            new Random().NextBytes(buffer);
            return buffer;
        }
    }
    
}
