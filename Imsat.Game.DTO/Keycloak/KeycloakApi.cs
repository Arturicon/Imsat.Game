using Imsat.Vtd.NodeJsNative.Stuff;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime;
using System.Threading.Tasks;

namespace Imsat.Web.Keycloak
{

    public class KeycloakApi
    {
        protected readonly HttpClient _httpClient;
        protected readonly KeycloakSettings _settings;

        public KeycloakApi(HttpClient httpClient, KeycloakSettings KeycloakSettings)
        {
            _httpClient = httpClient;
            _settings = KeycloakSettings;
        }


        public async Task<UmaTicketResponse> OpenSession_UMA(
            string tokenEndpoint,
            string clientId,
            string clientSecret)
        {
            var parameters = new Dictionary<string, string>
            {
                { "client_id", clientId },
                { "audience", clientId },
                { "client_secret", clientSecret },
                { "grant_type", "urn:ietf:params:oauth:grant-type:uma-ticket" }
            };

            var response = await _httpClient.PostAsync(tokenEndpoint, new FormUrlEncodedContent(parameters));
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return null;
            }
            var responseDto = await response.Content.ReadFromJsonAsync<UmaTicketResponse>();
            return responseDto;
        }




        /// <summary>
        /// Получить все настройки и адресса для realm
        /// </summary>
        /// <param name="metadataAddress"></param>
        /// <returns></returns>
        public async Task<OpenIdConfig> GetMetadata(string metadataAddress)
        {
            var response = await _httpClient.GetAsync(metadataAddress);
            var result = await response.Content.ReadFromJsonAsync<OpenIdConfig>();
            return result;
        }

        //public async Task<ApiCallResult<IEnumerable<UserDto>>> GetGroupUsers(string id, string token)
        //{
        //    token = token.Replace("Bearer", "").Trim();
        //    var uri = new Uri($"{_settings.Authority}/custom-realm-resource-factory-user-search/group-members/{id}", UriKind.Absolute);
        //    var httpRequestMessage = new HttpRequestMessage()
        //    {
        //        Method = HttpMethod.Get,
        //        RequestUri = uri,
        //    };
        //    httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        //    var response = await _httpClient.SendAsync(httpRequestMessage);
        //    if (!response.IsSuccessStatusCode)
        //    {
        //        var error = await response.Content.ReadAsStringAsync();
        //        return ApiCallResult.CreateError<IEnumerable<UserDto>>(error);
        //    }
        //    var result = await response.Content.ReadFromJsonAsync<IEnumerable<UserDto>>();
        //    return ApiCallResult.CreateSuccess(result);
        //}


        //public async Task<ApiCallResult<ShortGroupDescriptionDto>> GetGroup(string token)
        //{
        //    token = token.Replace("Bearer", "").Trim();
        //    var uri = new Uri($"{_settings.Authority}/custom-realm-resource-factory-admin-groups-search/apart-search?search=ЦНИИ \"Подвал\"", UriKind.Absolute);
        //    var httpRequestMessage = new HttpRequestMessage()
        //    {
        //        Method = HttpMethod.Get,
        //        RequestUri = uri,
        //    };
        //    httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        //    var response = await _httpClient.SendAsync(httpRequestMessage);
        //    if (!response.IsSuccessStatusCode)
        //    {
        //        var error = await response.Content.ReadAsStringAsync();
        //        return ApiCallResult.CreateError<ShortGroupDescriptionDto>(error);
        //    }
        //    var result = await response.Content.ReadFromJsonAsync<List<ShortGroupDescriptionDto>>();
        //    return ApiCallResult.CreateSuccess(result.FirstOrDefault()); //todo don't uderstand why server returns list
        //}
    }



}

