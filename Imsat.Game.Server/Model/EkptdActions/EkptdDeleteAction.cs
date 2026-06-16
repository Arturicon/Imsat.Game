using Imsat.Game.Server.Model.ProxyEkptd;
using Imsat.Vtd.NodeJsNative;
using Imsat.Vtd.NodeJsNative.Stuff;

namespace Imsat.Game.Server.Model.EkptdActions
{

    public class EkptdDeleteAction : IEkptdAction
    {
        private readonly int _folderId;
        private readonly NodeJsNativeVtdApi _api;

        public EkptdDeleteAction(int folderId, NodeJsNativeVtdApi api)
        {
            _folderId = folderId;
            _api = api;
        }

        async Task<ApiCallResult> IEkptdAction.Execute()
        {
            var phaseFolder = ProxyEkptdDirectory.Create(_api, _folderId);
            var documents = await phaseFolder.GetDocuments(DocumentState.Working);
            foreach (var document in documents)
            {
                var result = await document.DeleteDocumentAsync();
                if (!result.IsSuccess)
                    return ApiCallResult.CreateError(result.ErrorMessage);
            }
            return ApiCallResult.CreateSuccess();
        }
    }
}
