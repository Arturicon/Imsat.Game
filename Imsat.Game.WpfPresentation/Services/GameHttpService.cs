using Imsat.Com.UngredForDummies;
using Imsat.Game.DTO;
using Imsat.Game.DTO.Api;
using Imsat.Game.DTO.DTos;
using Imsat.Game.WpfPresentation.Services.Interfaces;
using Imsat.Game.WpfPresentation.Settings;
using Imsat.Vtd.NodeJsNative.Stuff;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Web.Routing;
using System.Web.UI.WebControls;
using System.Windows;
using System.Xml.Linq;
using Ungred;

namespace Imsat.Game.WpfPresentation.Services
{
    public class GameHttpService
    {
        private readonly HttpClient _httpClient;

        public GameHttpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiCallResult> InitializeAndAuthorizeVtdApi(CmdStartupSettings settings)
        {
            try
            {
                JsonContent content = JsonContent.Create(settings);
                var response = await _httpClient.PostAsync($"game/initialize-vtd", content);
                if (response.IsSuccessStatusCode)
                    return ApiCallResult.CreateSuccess();
                var error = await response.Content.ReadAsStringAsync();
                return ApiCallResult.CreateError(error);
            }
            catch (Exception ex)
            {
                return ApiCallResult.CreateError(ex.Message);
            }
        }
        public async Task<ApiCallResult<GameResponse>> CreateGameSession(IEnumerable<int> pageIds)
        {
            var response = await _httpClient.PostAsJsonAsync($"game/create-game-session", new { PageIds = pageIds });
            if (response.IsSuccessStatusCode)
            {
                var result = await GetResultFromContent<GameResponse>(response);
                if (result != null)
                    return ApiCallResult.CreateSuccess(result);
            }
            return ApiCallResult.CreateError<GameResponse>("Не удалось загрузить ни одни лист");
        }
        public async Task<ApiCallResult<GameResponse>> CreateGameSession(int gameId)
        {
            var response = await _httpClient.PostAsJsonAsync($"game/create-game-session", new { GameId = gameId });
            if (response.IsSuccessStatusCode)
            {
                var result = await GetResultFromContent<GameResponse>(response);
                if (result != null)
                    return ApiCallResult.CreateSuccess(result);
            }
            return ApiCallResult.CreateError<GameResponse>("Не удалось загрузить ни одни лист");
        }



        public async Task<ApiCallResult<FileResult>> GetFileFromServer(int pageId)
        {
            try
            {
                var path = $"game/get-file-from-server?pageId={pageId}";
                using var reqmsg = new HttpRequestMessage(HttpMethod.Get, path);
                using var response = await _httpClient.SendAsync(reqmsg);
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

        public async Task<ApiCallResult> SaveSchemeToServer(Stream stream, string name, int pageId)
        {
            stream.Seek(0, SeekOrigin.Begin);
            using var multipartFormContent = new MultipartFormDataContent();
            var fileStreamContent = new StreamContent(stream);
            multipartFormContent.Add(fileStreamContent, name: "file", fileName: $"{name}.ung");
            using var response = await _httpClient.PutAsync($"game/save-scheme-to-server?pageId={pageId}", multipartFormContent);
            var responseText = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
                return ApiCallResult.CreateSuccess(responseText);
            return ApiCallResult.CreateError(responseText);
        }


        public async Task<ApiCallResult<CalculationResult>> GetCalculationResultImmediately(int gameId, string memberName, byte[] file)
        {
            using var multipartFormContent = new MultipartFormDataContent();
            var schemeStreamContent = new StreamContent(new MemoryStream(file));
            var nameContent = new StringContent(memberName);
            multipartFormContent.Add(schemeStreamContent, name: "file", fileName: memberName);
            multipartFormContent.Add(nameContent, "member");
            using var response = await _httpClient.PostAsync($"game/calculation-immediately?gameId={gameId}", multipartFormContent);
            if (response.IsSuccessStatusCode)
            {
                var result = await GetResultFromContent<CalculationResult>(response);
                if (result != null)
                    return ApiCallResult.CreateSuccess(result);
            }
            return ApiCallResult.CreateError<CalculationResult>("Произошла ошибка на сервере");
        }

        public async Task<ApiCallResult<GameResponse>> CreateTrainingGame(string memberName, byte[] file, SystemSettings settings)
        {
            var dtoSettings = SystemSettings.ToDto(settings);
            using var multipartFormContent = new MultipartFormDataContent();
            var schemeStreamContent = new StreamContent(new MemoryStream(file));
            schemeStreamContent.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
            var settingsStreamContent = new StreamContent(GetStream(dtoSettings));
            settingsStreamContent.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
            var nameContent = new StringContent(memberName);
            multipartFormContent.Add(schemeStreamContent, name: "file", fileName: memberName);
            multipartFormContent.Add(settingsStreamContent, name: "settings", fileName: "settings");
            multipartFormContent.Add(nameContent, "member");
            using var response = await _httpClient.PostAsync("game/create-training-game", multipartFormContent);
            if (response.IsSuccessStatusCode)
            {
                var result = await GetResultFromContent<GameResponse>(response);
                if (result != null)
                    return ApiCallResult.CreateSuccess(result);
            }
            return ApiCallResult.CreateError<GameResponse>("Не удалось загрузить ни одни лист");

            Stream GetStream(object graph)
            {
                var ms = new MemoryStream();
                new BinaryFormatter().Serialize(ms, graph);
                return ms;
            }
        }



        public async Task<ApiCallResult> StartGame(int gameId, SystemSettings settings, GameMode mode = GameMode.AdminPanel)
        {
            var dtoSettings = SystemSettings.ToDto(settings);
            var response = await _httpClient.PostAsJsonAsync($"game/start-game?gameId={gameId}&mode={mode}", dtoSettings);
            if (response.IsSuccessStatusCode)
            {
                return ApiCallResult.CreateSuccess();
            }
            var error = await response.Content.ReadAsStringAsync();
            return ApiCallResult.CreateError(error.Trim('"'));
        }



        public async Task<ApiCallResult> StopGame(int gameId)
        {
            var response = await _httpClient.GetAsync($"game/stop-game?gameId={gameId}");
            if (response.IsSuccessStatusCode)
            {
                return ApiCallResult.CreateSuccess();
            }
            return ApiCallResult.CreateError("Ошибка");
        }
        public async Task<ApiCallResult> ContinueGame(int gameId)
        {
            var response = await _httpClient.GetAsync($"game/continue-game?gameId={gameId}");
            if (response.IsSuccessStatusCode)
            {
                return ApiCallResult.CreateSuccess();
            }
            return ApiCallResult.CreateError("Ошибка");
        }


        public async Task<ApiCallResult> ResetGame(int gameId)
        {
            var response = await _httpClient.GetAsync($"game/reset-game?gameId={gameId}");
            if (response.IsSuccessStatusCode)
            {
                return ApiCallResult.CreateSuccess();
            }
            return ApiCallResult.CreateError("Ошибка");
        }
        public async Task<ApiCallResult<CalculationResult>> GetCalculationResult(int gameId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"game/get-calculation-result?gameId={gameId}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await GetResultFromContent<CalculationResult>(response);
                    if (result != null)
                        return ApiCallResult.CreateSuccess(result);
                }
                return ApiCallResult.CreateError<CalculationResult>("Ошибка");
            }
            catch (Exception ex)
            {
                return ApiCallResult.CreateError<CalculationResult>(ex.Message.Trim('"'));
            }
        }
        public async Task<ApiCallResult<GamePlayStatus>> GetGameState(int gameId)
        {
            //var response = await _httpClient.GetAsync($"get-game-state?gameId={gameId}");
            var response = await _httpClient.GetAsync($"game/get-status?gameId={gameId}");
            if (response.IsSuccessStatusCode)
            {
                var result = await GetResultFromContent<GamePlayStatus>(response);
                return ApiCallResult.CreateSuccess(result);
            }
            return ApiCallResult.CreateError<GamePlayStatus>("Ошибка");
        }
        public async Task<ApiCallResult> SaveSystemSettings(SystemSettings settings, int gameId)
        {
            var response = await _httpClient.PostAsJsonAsync($"game/save-system-settings?gameId={gameId}", new { Settings = SystemSettings.ToDto(settings) });
            if (response.IsSuccessStatusCode)
            {
                return ApiCallResult.CreateSuccess();
            }
            return ApiCallResult.CreateError("Ошибка");
        }
        //public async Task<ApiCallResult<SystemSettings>> GetSystemSettings()
        //{
        //    try
        //    {
        //        var res = new SystemSettings();//todo from game
        //        return ApiCallResult.CreateSuccess(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        //todo log
        //        return ApiCallResult.CreateError<SystemSettings>(ex.Message.Trim('"'));
        //    }
        //}
        public async Task<ApiCallResult> SaveMemberSettings(IEnumerable<InitialDataDto> data, int gameId)
        {
            var response = await _httpClient.PostAsJsonAsync($"game/save-member-settings?gameId={gameId}", new { data });
            if (response.IsSuccessStatusCode)
            {
                return ApiCallResult.CreateSuccess();
            }
            return ApiCallResult.CreateError("Ошибка");
        }

        public async Task<ApiCallResult<IEnumerable<MemberPackDto>>> GetMembers(int gameId)
        {
            var response = await _httpClient.GetAsync($"game/get-members?gameId={gameId}");

            if (response.IsSuccessStatusCode)
            {
                var result = await GetResultFromContent<IEnumerable<MemberPackDto>>(response);
                if (result != null)
                    return ApiCallResult.CreateSuccess(result);
            }
            return ApiCallResult.CreateError<IEnumerable<MemberPackDto>>("Ошибка");
        }
        public async Task<ApiCallResult> ClearMembers(int gameId)
        {
            var response = await _httpClient.GetAsync($"game/clear-members?gameId={gameId}");
            if (response.IsSuccessStatusCode)
            {
                return ApiCallResult.CreateSuccess();
            }
            return ApiCallResult.CreateError("Ошибка");
        }

        public async Task<ApiCallResult<string>> UnloadSettings(int gameId)
        {
            var response = await _httpClient.GetAsync($"game/unload-settings?gameId={gameId}");
            if (response.IsSuccessStatusCode)
            {
                var result = await GetResultFromContent<string>(response);
                if (result != null)
                    return ApiCallResult.CreateSuccess(result);
            }
            return ApiCallResult.CreateError<string>("Ошибка");
        }
        public async Task<ApiCallResult> LoadSettings(string jsonString, int gameId)
        {
            var response = await _httpClient.PostAsJsonAsync($"game/load-settings?gameId={gameId}", jsonString);
            if (response.IsSuccessStatusCode)
            {
                return ApiCallResult.CreateSuccess();
            }
            return ApiCallResult.CreateError("Ошибка");
        }


        public async Task<ApiCallResult<byte[]>> GetFile(int memberId)
        {
            var response = await _httpClient.GetByteArrayAsync($"game/get-file?gameId={App.GameSessionId.Value}&memberId={memberId}");
            return ApiCallResult.CreateSuccess(response);
        }

        private async Task<T> GetResultFromContent<T>(HttpResponseMessage response)
        {
            var json = await response.Content.ReadAsStringAsync();
            if (!string.IsNullOrEmpty(json))
                return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json);
            return default;
        }


    }
}

