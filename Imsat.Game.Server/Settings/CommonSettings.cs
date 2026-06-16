using Newtonsoft.Json;

namespace Imsat.Game.Server.Settings
{
    public class CommonSettings
    {        
        public string[]? Superadmins { get; set; }
        public string VtdAddress { get; set; } = "";
        public int VtdPort { get; set; }
        public string DbSchema { get; set; } = "";
    }
}
