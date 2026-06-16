using Imsat.Api.NodejsSqlProxy;
using Imsat.Game.DTO;
using Imsat.Web.Keycloak;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Windows.Forms;


namespace Imsat.Game.WpfPresentation.Settings
{
    public class StartupSettings
    {
        public CmdStartupSettings Cmd { get; set; }
        public JsonStarupSettings AppSettings {  get; set; }
        public Phase Phase { get; set; }
    }
    public class CmdStartupSettings
    {
        [JsonProperty("pages")]
        public List<int> VtdPages { get; } = new List<int>();
        
        [JsonProperty("login")]
        public string Login { get; set; }
        [JsonProperty("password")]
        public string Password { get; set; }
        [JsonProperty("vtdToken")]
        public string VtdToken { get; set; } = "";
        [JsonIgnore]
        public bool IsDebug { get; set; }

        [JsonIgnore]
        public string FilePath { get; set; }

        [JsonIgnore]
        public GameMode? Mode { get; set; }
        [JsonIgnore]
        public Phase Phase { get; set; }

        [JsonIgnore]
        public int TepmlateId {  get; set; }

        [JsonIgnore]
        public int VtdPageId { get; set; }
        [JsonIgnore]
        public Guid FileId { get; set; }

        [JsonIgnore]
        public int GameId { get; set; }

        [JsonIgnore]

        public NodeJsConnectInfo ConnectInfo { get; } = new NodeJsConnectInfo
        {
            //AuthAdress = "http://192.168.1.5",
            //DbAdress = "http://192.168.1.5",
            //AuthPort = 4000,
            //DbPort = 5000,
            //DbSchema = "apkdklogs"
        };
    }
}
