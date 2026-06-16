namespace Imsat.Game.Server.Services
{
    using Microsoft.AspNetCore.Http;

    public class TokenReaderService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TokenReaderService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? GetAccessToken()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if(httpContext == null) return null;

            var authHeader = httpContext.Request.Headers["Authorization"].FirstOrDefault();

            if (string.IsNullOrEmpty(authHeader))
                return null;

            if (authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return authHeader.Substring("Bearer ".Length).Trim();
            }

            return authHeader;
        }
    }
}
