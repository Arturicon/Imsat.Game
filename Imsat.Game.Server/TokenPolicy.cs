using Microsoft.AspNetCore.Authentication;

namespace Imsat.Game.Server
{
    internal static class TokenPolicy
    {
        public static string GetFrontendApiToken(string? queryToken, HttpContext httpContext)
        {
            if(!string.IsNullOrEmpty(queryToken)) { return queryToken; }
            /*?? HttpContext.Session?.GetString("token")*/
            var authResult = httpContext.Features.Get<IAuthenticateResultFeature>()?.AuthenticateResult;
            
            if (null == authResult) return string.Empty;
            
            //if(null!=authResult.Principal)
            //{
            //    if (authResult.Principal.IsInRole("Admin") == true)
            //        return "adminToken";
            //    if (authResult.Principal.IsInRole("User"))
            //        return "userToken";
            //}
            var accessToken = authResult.Properties?.GetTokenValue("access_token");
            if(null!= accessToken && authResult.Properties?.GetTokenValue("token_type") == "Bearer")
            {
                return $"Bearer {accessToken}";
            }
            //if (Token != null) Token = $"Bearer {Token}";

            return string.Empty;
        }
        
    }
}
