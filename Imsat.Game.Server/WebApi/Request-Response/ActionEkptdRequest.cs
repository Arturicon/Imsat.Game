using Imsat.Game.Server.WebApi.DTOs;

namespace Imsat.Game.Server.WebApi.Request_Response
{
    public class ActionEkptdRequest
    {
        public Guid VtdKey {  get; set; }
        public int? ChosenFolderId { get; set; }
        public int? SourceFolderId { get; set; }
        public EkptdAction Action { get; set; }
        public string? FolderName {  get; set; }
        public string? NewFolderName {  get; set; }
    }
}
