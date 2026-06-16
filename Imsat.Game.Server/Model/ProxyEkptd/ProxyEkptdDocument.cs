using Imsat.Vtd.NodeJsNative;
using Imsat.Vtd.NodeJsNative.Model;
using Imsat.Vtd.NodeJsNative.Stuff;
using static Imsat.Vtd.NodeJsNative.V0GetDocuments;

namespace Imsat.Game.Server.Model.ProxyEkptd
{
    class ProxyEkptdDocument
    {
        private readonly NodeJsNativeVtdApi _api;

        private ProxyEkptdDocument(ReturnValue value, NodeJsNativeVtdApi api)
        {
            Value = value;
            _api = api;
        }

        public async Task<IEnumerable<ProxyEkptdList>> GetLists()
        {
            return (await _api.V0GetListsByObject(Value.ObjectId)).Value.Select(x => ProxyEkptdList.CreateProxyList(x, _api));
        }
        public ReturnValue Value { get; private set; }

        public static ProxyEkptdDocument CreateProxyDocument(V0GetDocuments.ReturnValue returnValue, NodeJsNativeVtdApi api)
        {
            return new ProxyEkptdDocument(returnValue, api);
        }
        public static async Task<ProxyEkptdDocument?> CreateProxyDocument(int id, NodeJsNativeVtdApi api, Vtd.NodeJsNative.DocumentState state)
        {
            var docsRes = await api.V0GetDocuments(id, state);
            if (!docsRes.IsSuccess || !docsRes.Value.Any())
                return null;
            return new ProxyEkptdDocument(docsRes.Value.First(), api);
        }

        public async Task<ApiCallResult<int>> AddListAsync(string name, byte[] data, PageType pageType = PageType.Ungred)
        {
            using var ms = new MemoryStream(data);  
            return await _api.V0AddList(Value.ObjectId, name, pageType, ms);
        }

        public async Task<ApiCallResult> ArchiveDocumentAsync()
        {
            var resultC = await _api.V0DirectSendToControl(Value.ObjectId);
            var resultA = await _api.V0SendDocumentToArchive(Value.ObjectId);
            if (resultA.IsSuccess && resultC.IsSuccess)
                return ApiCallResult.CreateSuccess();
            return ApiCallResult.CreateError(resultA.ErrorMessage + ", " + resultC.ErrorMessage);
        }

        public async Task<ApiCallResult> DeleteDocumentAsync()
        {
            var resultC = await _api.V0DirectSendToControl(Value.ObjectId);
            var resultA = await _api.V0DeleteObject(Value.ObjectId);
            if (resultA.IsSuccess && resultC.IsSuccess)
                return ApiCallResult.CreateSuccess();
            else
                return ApiCallResult.CreateError(resultA.ErrorMessage + ", " + resultC.ErrorMessage);
        }
    }
}
