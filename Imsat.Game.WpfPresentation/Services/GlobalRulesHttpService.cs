using ControlzEx.Standard;
using Imsat.Game.DTO.OrderRules;
using Imsat.Game.WpfPresentation.Services.Interfaces;
using Imsat.Game.WpfPresentation.Utilities;
using Imsat.Vtd.NodeJsNative.Stuff;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Imsat.Game.WpfPresentation.Services
{
    public class GlobalRulesHttpService : IGlobalRulesService
    {
        private HttpClient _httpClient;
        
        public GlobalRulesHttpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<OrderRulesDto> GetGlobalRules()
            => (await _httpClient.GetFromJsonNewtonsoftAsync<OrderRulesDto>($"model/rules"))
            ?? throw new Exception($"cant read {nameof(OrderRulesDto)} from response");


        public async Task<OrderRulesDto> GetGlobalRulesDefault()
            => (await _httpClient.GetFromJsonNewtonsoftAsync<OrderRulesDto>($"model/rules/default"))
            ?? throw new Exception($"cant read {nameof(OrderRulesDto)} from response");        

        public async Task<OkSetRulesDto> SetGlobalRules(OrderRulesDto value)
        { 
            var response = await _httpClient.PostAsync($"model/rules/set", JsonContent.Create(value));
            if (!response.IsSuccessStatusCode)
                throw new Exception(response.StatusCode.ToString());
            return await response.Content.ReadFromJsonAsync<OkSetRulesDto>() ?? throw new Exception($"cant read {nameof(OkSetRulesDto)} from response");           
        }       
    }
}

