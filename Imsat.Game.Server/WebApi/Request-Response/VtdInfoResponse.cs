namespace Imsat.Game.Server.WebApi.Request_Response
{
    public class VtdInfoResponse
    {
        public string Name { get; set; }
        public int Id { get; set; }
        public IEnumerable<VtdInfoResponse>? Children { get; set; }
    }
}
