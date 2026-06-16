using IdentityModel.OidcClient.Browser;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Threading;

namespace Wpf
{
    internal abstract class SystemBrowserBase : IBrowser
    {
        protected void StartSystemBrowser(string startUrl)
        {
            Process.Start(new ProcessStartInfo(startUrl) { UseShellExecute = true });
        }
        public abstract Task<BrowserResult> InvokeAsync(BrowserOptions options, CancellationToken cancellationToken = default);
    }
}
