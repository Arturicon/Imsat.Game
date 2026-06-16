using Imsat.Api.NodejsSqlProxy;
using System.Collections.Generic;


namespace Imsat.Game.Model.Settings
{
    public class StartupSettings
    {
        public List<int> VtdPages { get; set;} 
        public string? Login { get; set; }
        public string? Password { get; set; }
        public string? VtdToken { get; set; }

        public NodeJsConnectInfo ConnectInfo { get; set; } = new NodeJsConnectInfo();
    }
}
