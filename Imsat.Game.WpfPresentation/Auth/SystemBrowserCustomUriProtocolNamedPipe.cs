using IdentityModel.OidcClient.Browser;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.AspNetCore.WebUtilities;

namespace Wpf
{
    internal class SystemBrowserCustomUriProtocolNamedPipe : SystemBrowserBase
    {        
        private readonly string _pipeName;

        public SystemBrowserCustomUriProtocolNamedPipe(string pipeName)
        {
            _pipeName = pipeName;
        }
        
        public override async Task<BrowserResult> InvokeAsync(BrowserOptions options, CancellationToken cancellationToken = default)
        {
            StartSystemBrowser(options.StartUrl);
            var result = new BrowserResult();
            var callbackManager = new PipeCallbackManager(_pipeName);
            var response = await callbackManager.RunServer();
            var uri = new Uri(response);
            var query = QueryHelpers.ParseQuery(uri.Query);           

            if (query.ContainsKey("code"))
            {                
                result.ResultType = BrowserResultType.Success;
            }
            else if (options.StartUrl.Contains("/logout") && uri.AbsoluteUri.StartsWith(options.EndUrl))
            {
                
                result.ResultType = BrowserResultType.Success;
            }
            else
            {                
                result.ResultType = BrowserResultType.UnknownError;
            }
            if(result.ResultType == BrowserResultType.Success)
                result.Response = uri.AbsoluteUri;

            return result;
        }
    }
}
