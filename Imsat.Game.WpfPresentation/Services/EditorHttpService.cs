using Imsat.Vtd.NodeJsNative.Stuff;
using Imsat.Web.Keycloak;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Imsat.Game.WpfPresentation.Services
{
    public class EditorHttpService
    {
        private readonly HttpClient _httpClient;

        public EditorHttpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiCallResult<ShortGroupDescriptionDto>> GetGroup(string accessToken)
        {
            try
            {
                var httpRequestMessage = new HttpRequestMessage()
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri($"keycloak/get-group", UriKind.Relative),
                };
                httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                var response = await _httpClient.SendAsync(httpRequestMessage);
                var body = await response.Content.ReadFromJsonAsync<ShortGroupDescriptionDto>();
                if (body == null)
                    return ApiCallResult.CreateError<ShortGroupDescriptionDto>("get-group return null");
                return ApiCallResult.CreateSuccess(body);

            }
            catch (Exception ex)
            {
                return ApiCallResult.CreateError<ShortGroupDescriptionDto>(ex.Message);
            }

        }
        public async Task<ApiCallResult<IEnumerable<UserDto>>> GetGroupUsers(string accessToken)
        {
            try
            {
                var httpRequestMessage = new HttpRequestMessage()
                {
                    Method = HttpMethod.Get,
                    RequestUri = new Uri($"keycloak/get-group-users", UriKind.Relative),
                };
                httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                var response = await _httpClient.SendAsync(httpRequestMessage);
                if(!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception(error);
                }
                var body = await response.Content.ReadFromJsonAsync<IEnumerable<UserDto>>();
                if (body == null)
                    return ApiCallResult.CreateError<IEnumerable<UserDto>>("get-group-users return null");
                return ApiCallResult.CreateSuccess(body);
            }
            catch (Exception ex)
            {
                return ApiCallResult.CreateError<IEnumerable<UserDto>>(ex.Message);
            }

        }
    }
}

