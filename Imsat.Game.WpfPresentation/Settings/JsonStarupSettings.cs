using Imsat.Web.Keycloak;
using System.Collections.Generic;

namespace Imsat.Game.WpfPresentation.Settings
{
    public class JsonStarupSettings
    {
        public string AuthAddress { get; set; }
        public int? AuthPort { get; set; }
        public string DbAddress { get; set; }
        public int? DbPort { get; set; }

        public string BothAddress { get; set; }
        public int? BothPort { get; set; }
        public string DbSchema { get; set; }
        public string Version { get; set; }
        public IEnumerable<string> AtomFlags { get; set; }
        public KeycloakSettings Keycloak { get; set; }
    }
}
