using Newtonsoft.Json;

namespace Imsat.Game.Server.WebApi.Request_Response
{
    public class SaveGameResponse
    {
        public static SaveGameResponse CreateSuccess(int id) => new SaveGameResponse { Id = id };
        public static SaveGameResponse CreateError(params string[] errors) => new SaveGameResponse { Id = -1, Errors = errors ?? throw new ArgumentNullException(nameof(errors)) };


        [JsonProperty("id")] public int Id { get; private set; }
        [JsonProperty("errors")] public string[] Errors { get; private set; } = new string[0];
    }
}
