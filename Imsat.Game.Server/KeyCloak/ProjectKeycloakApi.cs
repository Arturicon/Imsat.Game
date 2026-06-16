using Imsat.Game.DTO.Api;
using Imsat.Game.Server.Settings;
using Imsat.Game.Server.WebApi;
using Imsat.Web.Keycloak;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;


namespace KeyCloak;

public class ProjectKeycloakApi
{
    private readonly HttpClient _httpClient;
    private readonly KeycloakConfiguration _configuration;
    private readonly KeycloakApi _keycloak;

    public ProjectKeycloakApi(HttpClient httpClient, KeycloakConfiguration configuration, KeycloakApi keycloak)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _keycloak = keycloak;
    }


    public async Task<IEnumerable<UserDto>> GetGroupUsers(params string[] groupNames)
    {
        var session = await _keycloak.OpenSession_UMA(
            _configuration.TokenEndpoint,
            _configuration.ClientId,
            _configuration.ClientSecret);
        if (session == null)
            return Array.Empty<UserDto>();
        var allGroupUsers = new List<UserDto>();
        foreach (var groupName in groupNames)
        {
            var group = await GetGroup(session, groupName);
            if (group is null)
                continue;
            var groupUsers = await GetGroupUsers(group.Id, session.AccessToken);
            if (groupUsers is null)
                continue;
            allGroupUsers.AddRange(groupUsers);
        }
        return allGroupUsers;
    }

    //private async Task<UmaTicketResponse?> OpenSession_UMA(string clientId, string clientSecret, string audience)
    //{
    //    var uri = new Uri(_keycloakSettings.Value.TokenExchange, UriKind.Absolute);
    //    var parameters = new Dictionary<string, string>
    //    {
    //        { "client_id", _keycloakSettings.Value.ClientId },
    //        { "audience", _keycloakSettings.Value.ClientId },
    //        { "client_secret", _keycloakSettings.Value.ClientSecret },
    //        { "grant_type", "urn:ietf:params:oauth:grant-type:uma-ticket" }
    //    };

    //    var response = await _httpClient.PostAsync(uri, new FormUrlEncodedContent(parameters));
    //    if (!response.IsSuccessStatusCode)
    //        return null;
    //    var responseDto = await response.Content.ReadFromJsonAsync<UmaTicketResponse>();
    //    return responseDto;
    //}

    public async Task<ShortGroupDescriptionDto?> GetGroup(UmaTicketResponse authResponseDto, string group)
    {
        var g1 = group.Trim('/');
        var uri = new Uri($"auth/realms/{_configuration.Realm}/custom-realm-resource-factory-admin-groups-search/apart-search?search={g1}", UriKind.Relative);

        try
        {
            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = uri,
            };
            httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authResponseDto.AccessToken);
            var response = await _httpClient.SendAsync(httpRequestMessage);
            if (!response.IsSuccessStatusCode)
                return null;
            var result = await response.Content.ReadFromJsonAsync<List<ShortGroupDescriptionDto>>();
            return result.FirstOrDefault(); //todo don't uderstand why server returns list
        }
        catch(Exception ex)
        {
            throw;
        }

    }

    private async Task<IEnumerable<UserDto>?> GetGroupUsers(string groupId, string token)
    {
        var uri = new Uri($"auth/realms/{_configuration.Realm}/custom-realm-resource-factory-user-search/group-members/{groupId}", UriKind.Relative);
        var httpRequestMessage = new HttpRequestMessage
        {
            Method = HttpMethod.Get,
            RequestUri = uri,
        };
        httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await _httpClient.SendAsync(httpRequestMessage);
        if (!response.IsSuccessStatusCode)
            return Array.Empty<UserDto>();
        var result = await response.Content.ReadFromJsonAsync<List<UserDto>>();
        return result;
    }

}
