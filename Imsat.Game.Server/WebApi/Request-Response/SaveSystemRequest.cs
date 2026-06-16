using Imsat.Game.DTO.DTos.Settings;

namespace Imsat.Game.Server.WebApi.Request_Response
{
    public class SaveSystemRequest
    {
        public SystemSettingsDto Settings { get; set; } = default(SystemSettingsDto);
    }
}
