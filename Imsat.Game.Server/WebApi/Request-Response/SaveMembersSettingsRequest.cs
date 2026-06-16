using Imsat.Game.DTO;

namespace Imsat.Game.Server.WebApi.Request_Response
{
    public class SaveMembersSettingsRequest
    {
        public IEnumerable<InitialDataDto> Data {  get; set; }
    }
}
