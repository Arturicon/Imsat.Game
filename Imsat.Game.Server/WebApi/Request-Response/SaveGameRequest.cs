namespace Imsat.Game.Server.WebApi.Request_Response
{
    public class SaveGameRequest
    {
        public string Name { get; set; } = string.Empty;
        public int Id { get; set; }
        public CreatePhaseRequest[]? Phases { get; set; }
    }
}
