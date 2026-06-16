using Microsoft.Extensions.Options;
using System.Text.RegularExpressions;

namespace Imsat.Game.Server.Services.Implementation
{
    public class ConfigTokenService : ITokenService
    {
        private readonly IOptionsSnapshot<WhiteListSettings> _settings;

        public ConfigTokenService(IOptionsSnapshot<WhiteListSettings> settings)
        {
            _settings = settings;
        }
        public class WhiteListSettings
        {
            public string[]? Tokens { get; set; }
        }

        public bool IsAllowed(string token)
        {
            if (string.IsNullOrEmpty(token)) return false;

            var reToken = new Regex(@"^token\s+");
            reToken.Replace(token, "");
            token = token.Replace("token ", "");

            return _settings.Value.Tokens?.Contains(token) == true;
        }
    }
}
