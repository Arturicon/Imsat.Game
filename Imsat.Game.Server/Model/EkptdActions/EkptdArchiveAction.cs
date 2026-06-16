using Imsat.Game.Server.Model.ProxyEkptd;
using Imsat.Vtd.NodeJsNative;
using Imsat.Vtd.NodeJsNative.Stuff;

namespace Imsat.Game.Server.Model.EkptdActions
{
    public class EkptdArchiveAction : IEkptdAction
    {
        private readonly int _folderId;
        private readonly NodeJsNativeVtdApi _api;
        private readonly string _archiveName;

        public EkptdArchiveAction(int folderId, NodeJsNativeVtdApi api, string archiveName)
        {
            _folderId = folderId;
            _api = api;
            _archiveName = archiveName;
        }
        //async Task<ApiCallResult> IEkptdAction.Execute()
        //{
        //    IEkptdAction ekptdDeleteAction = new EkptdDeleteAction(_folderId, _api);
        //    IEkptdAction ekptdArchiveCopyAction = new EkptdArchiveCopyAction(_folderId, _api, _archiveName);
        //    var resultCopy = await ekptdArchiveCopyAction.Execute(); 
        //    if (!resultCopy.IsSuccess)
        //        return ApiCallResult.CreateError(resultCopy.ErrorMessage);
        //    var resultDelete = await ekptdDeleteAction.Execute();
        //    if (!resultDelete.IsSuccess)
        //        return ApiCallResult.CreateError(resultCopy.ErrorMessage);
        //    return ApiCallResult.CreateSuccess();
        //}

        async Task<ApiCallResult> IEkptdAction.Execute()
        {
            var originFolder = ProxyEkptdDirectory.Create(_api, _folderId);
            var allDocs =await originFolder.GetDocuments(DocumentState.Working);
            foreach (var folder in originFolder.ChildFolders)
            {
                var docs = await folder.GetDocuments(DocumentState.Working);
                foreach (var document in docs)
                {
                    var result = await document.ArchiveDocumentAsync();
                    if (!result.IsSuccess)
                        return ApiCallResult.CreateError(result.ErrorMessage);
                }
            }
            return ApiCallResult.CreateSuccess();
        }

    }
}
