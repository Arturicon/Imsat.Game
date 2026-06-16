using Imsat.Game.DTO.Api;
using Imsat.Game.WpfPresentation.Settings;
using Imsat.Vtd.NodeJsNative.Stuff;
using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace Imsat.Game.WpfPresentation.NewLogic
{
    class NewGameHttpService
    {
        private readonly HttpClient _httpClient;
        private readonly StartupSettings _startupSettings;

        public NewGameHttpService(HttpClient httpClient, StartupSettings startupSettings)
        {
            _httpClient = httpClient;
            _startupSettings = startupSettings;
        }

        public async Task<ApiCallResult> UpdateFile(Stream stream, string name)
        {
            stream.Seek(0, SeekOrigin.Begin);
            using var multipartFormContent = new MultipartFormDataContent();
            var fileStreamContent = new StreamContent(stream);
            multipartFormContent.Add(fileStreamContent, name: "file", fileName: $"{name}");
            using var response = await _httpClient.PutAsync($"editor/update-game-file?fileId={_startupSettings.Cmd.FileId}",
                multipartFormContent);
            var responseText = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
                return ApiCallResult.CreateSuccess(responseText);
            return ApiCallResult.CreateError(responseText);
        }
        public async Task<ApiCallResult<FileResult>> GetFile()
        {
            try
            {
                var path = $"editor/game-file?fileId={_startupSettings.Cmd.FileId}";
                using var reqmsg = new HttpRequestMessage(HttpMethod.Get, path);
                using var response = await _httpClient.SendAsync(reqmsg);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception(error);
                }
                var data = await response.Content.ReadAsByteArrayAsync();
                var file = new FileResult
                {
                    Stream = new MemoryStream(data),
                    Length = response.Content.Headers.ContentLength ?? 0,
                    Name = response.Content.Headers.ContentDisposition?.FileNameStar ?? ""
                };
                return ApiCallResult.CreateSuccess(file);
            }
            catch (Exception ex)
            {
                return ApiCallResult.CreateError<FileResult>(ex.ToString());
            }
        }
    }
}

