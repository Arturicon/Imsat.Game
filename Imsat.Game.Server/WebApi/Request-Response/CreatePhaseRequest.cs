namespace Imsat.Game.Server.WebApi.Request_Response
{
    public class CreatePhaseRequest
    {
        public Guid Id {  get; set; }
        public int OptionId {  get; set; }
        public int GameId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? DocumentName { get; set; }
        public string? Base64Document { get; set; }
        public byte[]? GetDocumentBytes() => Convert.FromBase64String(Base64Document);
        public bool HasDocument => !string.IsNullOrEmpty(Base64Document);
    }
}
