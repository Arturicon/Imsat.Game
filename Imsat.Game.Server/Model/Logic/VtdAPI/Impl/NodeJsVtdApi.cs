//using ICSharpCode.SharpZipLib.BZip2;
//using ICSharpCode.SharpZipLib.Zip;
using Imsat.Api.NodejsSqlProxy;
using Imsat.Vtd.NodeJsNative;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Imsat.Game.Model.Api.Impl
{
    public class NodeJsVtdApi : IVtdApi
    {
        private NodeJsNativeVtdApi _nativeApi;
        public NodeJsVtdApi(NodeJsProxyClient authClient, NodeJsProxyClient dbClient)
        {
            _nativeApi = new NodeJsNativeVtdApi(authClient, dbClient);

        }
            
        public bool IsAuthorized => _nativeApi.IsAuthorized;
        public Task ClearAuthToken() => _nativeApi.ClearAuthToken();

        public Task<bool> Login(string token) => _nativeApi.Login(token);
        public Task<bool> Authorize(string login, string password) => _nativeApi.Authorize(login, password);


        public async Task<PageData> GetPage(int pageId)
        {
            var native = await _nativeApi.V0GetList(
                _=>_.Map(x => x.ObjectId).Map(x => x.Name).Map(x => x.LastChange).Map(x => x.Data),
                pageId);
            if (null == native || !native.IsSuccess) return null;
            return new PageData
            {               
                Id = native.Value.ObjectId,
                Name = native.Value.Name,
                LastChange = native.Value.LastChange,                
                Data = native.Value.DataUncompressed
            };

        }
        public async Task<PageInfo> GetPageInfo(int pageId)
        {
            var native = await _nativeApi.V0GetListInfo(
                 _ => _.Map(x => x.ObjectId).Map(x => x.Name).Map(x => x.LastChange),
                pageId);
            if (null == native || !native.IsSuccess) return null;
            return new PageInfo
            {
                Id = native.Value.ObjectId,
                Name = native.Value.Name,
                LastChange = native.Value.LastChange,                
            };
        }
    }
}
