using Imsat.Game.WpfPresentation.Utilities;
using Imsat.Vtd.NodeJsNative.Stuff;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Imsat.Game.WpfPresentation.Services
{
    public class CommonHttpClient
    {
        private readonly HttpClient _httpClient;

        public CommonHttpClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiCallResult<FileResult>> GetTemplateFile(int templateId)
        {
            //var data = await _httpClient.GetByteArrayAsync($"training/get-file?id={templateId}");
            var response = await _httpClient.GetAsync($"training/get-file?id={templateId}");
            if (!response.IsSuccessStatusCode)
            {
                var message = await response.Content.ReadAsStringAsync();
                return ApiCallResult.CreateError<FileResult>(message);
            }
            var name = string.IsNullOrEmpty(response.Content.Headers.ContentDisposition?.FileNameStar) ?
                "unknown" :
                Uri.UnescapeDataString(response.Content.Headers.ContentDisposition?.FileNameStar);
            return ApiCallResult.CreateSuccess(new FileResult
            {
                Stream = await response.Content.ReadAsStreamAsync(),
                Length = response.Content.Headers.ContentLength ?? 0,
                Name = name
            });
        }
    }
}
