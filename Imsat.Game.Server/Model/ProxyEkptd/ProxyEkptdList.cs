using Imsat.Game.Model.Api;
using Imsat.Vtd.NodeJsNative;
using Imsat.Vtd.NodeJsNative.Model;
using Imsat.Vtd.NodeJsNative.Stuff;
using ListNamespace = Imsat.Vtd.NodeJsNative.V0GetListsByObject;

namespace Imsat.Game.Server.Model.ProxyEkptd
{
    class ProxyEkptdList
    {
        private readonly NodeJsNativeVtdApi _api;

        private ProxyEkptdList(ListNamespace.ReturnValue returnValue, NodeJsNativeVtdApi api)
        {
            Value = returnValue;
            _api = api;
        }
        public ListNamespace.ReturnValue Value { get; set; }

        public static ProxyEkptdList CreateProxyList(ListNamespace.ReturnValue returnValue, NodeJsNativeVtdApi api)
        {
            return new ProxyEkptdList(returnValue, api);
        }
        //public static async Task<ProxyEkptdList?> CreateProxyList(int id, NodeJsNativeVtdApi api)
        //{
        //    var result = await api.V0GetList(id);
        //    if(!result.IsSuccess)
        //        return null;
        //    return new ProxyEkptdList(result.Value., api);
        //}

        public async Task<V0GetList.ReturnValue> GetInfo()
        {
            var data = (await _api.V0GetList(Value.ObjectId)).Value;
            return data;
        }

        public async Task<byte[]> GetData()
        {
            var data = (await _api.V0GetList(Value.ObjectId)).Value.Data;
            return data;
        }

        //public static async Task<ApiCallResult> ChangeListAsync(NodeJsNativeVtdApi api, int id, int parentId, string name, byte[] data, PageType pageType)
        //{
        //    return await api.V0ChangeList(id, parentId, name, pageType, data);
        //}
        public static async Task<ApiCallResult> ChangeListAsync(NodeJsNativeVtdApi api, int id, int parentId, string name, Stream stream, PageType pageType)
        {
            return await api.V0ChangeList(id, parentId, name, pageType, stream);
        }
        public static async Task<PageData?> GetPageData(NodeJsNativeVtdApi api, int pageId)
        {
            var returnValue = await api.V0GetList(
                _ => _.Map(x => x.ObjectId).Map(x => x.Name)
                //.Map(x => x.LastChange).Map(x => x.Data)
                .Map(x => x.ParentId),
                pageId);
            if (null == returnValue || !returnValue.IsSuccess) return null;
            return new PageData
            {
                Id = returnValue.Value.ObjectId,
                ParentId = returnValue.Value.ParentId,
                Name = returnValue.Value.Name,
                LastChange = returnValue.Value.LastChange,
                Data = returnValue.Value.DataUncompressed
            };

        }
        public static async Task<PageInfo?> GetPageInfo(NodeJsNativeVtdApi api, int pageId)
        {
            var native = await api.V0GetListInfo(
                 _ => _.Map(x => x.ObjectId).Map(x => x.Name).Map(x => x.LastChange).Map(x => x.ParentId),
                pageId);
            if (null == native || !native.IsSuccess) return null;
            return new PageInfo
            {
                Id = native.Value.ObjectId,
                ParentId = native.Value.ParentId,
                Name = native.Value.Name,
                LastChange = native.Value.LastChange,
            };
        }
    }
}
