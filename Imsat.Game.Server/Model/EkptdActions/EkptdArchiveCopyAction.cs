using Imsat.Game.Server.Model.ProxyEkptd;
using Imsat.Vtd.NodeJsNative;
using Imsat.Vtd.NodeJsNative.Stuff;

namespace Imsat.Game.Server.Model.EkptdActions
{
    public class EkptdArchiveCopyAction : IEkptdAction
    {
        private readonly int _folderId;
        private readonly NodeJsNativeVtdApi _api;
        private readonly string _archiveName;
        private const int archiveId = 15136; //это статичная папка архива
        public EkptdArchiveCopyAction(int folderId, NodeJsNativeVtdApi api, string archiveName)
        {
            _folderId = folderId;
            _api = api;
            _archiveName = archiveName;
        }

        async Task<ApiCallResult> IEkptdAction.Execute()
        {
            var originFolder = ProxyEkptdDirectory.Create(_api, _folderId);
            var copyFolderName = !string.IsNullOrEmpty(_archiveName) ? _archiveName: $"{originFolder.Value.Name} {DateTime.Now:g}";
            var copyFolder = await ProxyEkptdDirectory.AddNewDirectory(_api, archiveId, copyFolderName, originFolder.Value.NativeObjectType);

            foreach (var folder in originFolder.ChildFolders)
            {
                var subFolder = await ProxyEkptdDirectory.AddNewDirectory(_api, copyFolder.Value!.ObjectId, folder.Value!.Name, folder.Value.NativeObjectType);
                var docs = await folder.GetDocuments(DocumentState.Working);
                foreach (var document in docs)
                {
                    var newDoc = await subFolder.AddDocumentAsync(document.Value.Name);
                    var lists = await document.GetLists();
                    foreach (var list in lists)
                    {
                        var data = await list.GetData();
                        await newDoc.AddListAsync(list.Value!.Name, data);
                    }
                    var result = await newDoc.ArchiveDocumentAsync();
                    if (!result.IsSuccess)
                        return ApiCallResult.CreateError(result.ErrorMessage);
                }
            }
            return ApiCallResult.CreateSuccess();
        }
    }
}
