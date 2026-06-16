using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Imsat.Game.WpfPresentation.Services
{
    public static class HttpClientNewtonsoft
    {
        public static async Task<T?> GetFromJsonNewtonsoftAsync<T>(this HttpClient client,string url)
        {
            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode || response.Content == null) throw new Exception($"wrong json resonse with code {response.StatusCode}");
            var json = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrEmpty(json)) throw new Exception($"wrong json resonse with code {response.StatusCode}. Empty json");
            
            return JsonConvert.DeserializeObject<T>(json);
        }
        public static async Task<T?> PostFromJsonNewtonsoftAsync<T>(this HttpClient client, string url)
        {
            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode || response.Content == null) throw new Exception($"wrong json resonse with code {response.StatusCode}");
            var json = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrEmpty(json)) throw new Exception($"wrong json resonse with code {response.StatusCode}. Empty json");

            return JsonConvert.DeserializeObject<T>(json);
        }
    }
}

