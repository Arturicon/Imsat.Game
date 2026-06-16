using IdentityModel.OidcClient;
using IdentityModel.OidcClient.Browser;
using System;
using System.Threading.Tasks;

namespace Wpf
{
    public static class Utils
    {
        public static async Task<LoginResult> LoginBrowser(this OidcClient client)
        {
            var state = await client.PrepareLoginAsync(new IdentityModel.Client.Parameters());

            IBrowser browser = null;
            var redirectUrl = new Uri(new Uri(client.Options.RedirectUri).AbsoluteUri);
            if (redirectUrl.Scheme == "http" && redirectUrl.Host == "localhost")
            {
                browser = new SystemBrowserLoopback();
            }
            else
            {
                browser = new SystemBrowserCustomUriProtocolNamedPipe(state.State);
            }
            var browserResult = await browser.InvokeAsync(new IdentityModel.OidcClient.Browser.BrowserOptions(state.StartUrl, redirectUrl.ToString()));
            return await client.ProcessResponseAsync(browserResult.Response, state);
        }
        public static async Task<BrowserResult> LogoutBrowser(this OidcClient client, string? idToken, string sessionId)
        {
            if (null == idToken) return new BrowserResult { ResultType = BrowserResultType.UnknownError, Error = "no identity token" };
            var redirectUrl = new Uri(new Uri(client.Options.PostLogoutRedirectUri).AbsoluteUri);

            var pipeName = Guid.NewGuid().ToString();

            var url = await client.PrepareLogoutAsync(new LogoutRequest
            {
                IdTokenHint = idToken,
                State = pipeName
            });

            IBrowser browser;
            if (redirectUrl.Scheme == "http" && redirectUrl.Host == "localhost")
            {
                browser = new SystemBrowserLoopback();
            }
            else
            {
                browser = new SystemBrowserCustomUriProtocolNamedPipe(pipeName);
            }
            return await browser.InvokeAsync(new BrowserOptions(url, redirectUrl.ToString()));
        }
    }

}

