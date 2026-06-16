using Microsoft.AspNetCore.Mvc;

namespace Imsat.Game.Server.WebApi.Request_Response
{
    public class VtdRegistrationRequest
    {
        [FromForm(Name = "vtdToken")]
        public string Token { get; set; }

        [FromForm(Name = "vtdPort")]
        public int VtdPort { get; set; }

        [FromForm(Name = "vtdAddress")]
        public string vtdAddress { get; set; }

        [FromForm(Name = "vtdScheme")]
        public string vtdScheme { get; set; }

        [FromForm(Name = "vtdDirId")]
        public int? SourceFolderId { get; set; }
    }
}
