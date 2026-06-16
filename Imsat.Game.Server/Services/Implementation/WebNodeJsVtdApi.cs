using Imsat.Api.NodejsSqlProxy;
using Imsat.Vtd.NodeJsNative;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using model = Imsat.Vtd.NodeJsNative.Model;
using Imsat.Vtd.NodeJsNative.Stuff;
using System.Net.Http.Headers;
using Imsat.Vtd.NodeJsNative.Model;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using Imsat.Game.Server.WebApi.DTOs;
using Imsat.Game.Server.Model.ProxyEkptd;
using Newtonsoft.Json.Linq;
using Imsat.Game.Server.Model;
using Imsat.Game.Server.Model.EkptdActions;
using Imsat.Game.Server.WebApi.Request_Response;
using static Humanizer.In;

namespace Imsat.Game.Server.Services.Implementation
{
    public class WebNodeJsVtdApi
    {
        private NodeJsNativeVtdApi? _api;
        public bool IsAuthorized => _api != null && _api.IsAuthorized;
        public async Task<ApiCallResult<NativeObjectsStorage>> GreateStorage()
        {
            var objectsResponsee = await _api.V0GetObjects();
            if (!objectsResponsee.IsSuccess)
                return ApiCallResult.CreateError<NativeObjectsStorage>(objectsResponsee.ErrorMessage);
            var storage = NativeObjectsStorage.Create(objectsResponsee.Value);
            return ApiCallResult.CreateSuccess(storage);
        }

        public async Task<NodeJsNativeVtdApi> Connect(string address, int port, string scheme)
        {
            _api = new NodeJsNativeVtdApi(
                new NodeJsProxyClient(address, port, false),
                new NodeJsProxyClient(new NodeJsConnectInfo { Address = address, Port = port, Schema = scheme }));

            return _api;
        }

        public Task<bool> Login(string token)
        {
            return _api != null ? _api.Login(token) : Task.Run(() => false);
        }
        public async Task<bool> Authorize(string login, string password)
        {
            return _api != null && await _api.Authorize(login, password);
        }
        public NodeJsNativeVtdApi InnerApi => _api;


        //public async Task<ApiCallResult> CheckCorrectness(int folderId)
        //{
        //    var phaseFolder = ProxyEkptdDirectory.Create(_api, folderId);
        //    if (phaseFolder.Value.ObjectType != ObjectType.Road)
        //        return ApiCallResult.CreateError("Выбрана некорректная файловая структура");
        //    return ApiCallResult.CreateSuccess();
        //}
        public async Task<ApiCallResult> PutGameSchemeToMembers(int folderId, byte[] docData, string? schemeName = null)
        {
            var phaseFolder = ProxyEkptdDirectory.Create(_api, folderId);
            var memberFolders = phaseFolder.ChildFolders.ToArray();
            //var memberFolders = phaseFolder.ChildFolders.Where(x => x.Value.ObjectType == ObjectType.Shch).ToArray();
            if (!memberFolders.Any() /*|| phaseFolder.Value.ObjectType != ObjectType.Road*/)
                return ApiCallResult.CreateError("Выбрана некорректная файловая структура");

            foreach (var memberFolder in memberFolders)
            {
                var newDoc = await memberFolder.AddDocumentAsync("Шаблон (auto)");
                var listName = schemeName ?? memberFolder.Value.Name;
                await newDoc.AddListAsync(listName, docData);
            }
            return ApiCallResult.CreateSuccess();
        }


        public IEkptdAction GetEkptdAction(EkptdAction action, ActionEkptdRequest data)
        {
            switch (action)
            {
                case EkptdAction.Delete:
                    return new EkptdDeleteAction(data.SourceFolderId!.Value, _api);
                case EkptdAction.ArchiveCopy:
                    return new EkptdArchiveCopyAction(data.SourceFolderId!.Value, _api, data.FolderName);
                case EkptdAction.Archive:
                    return new EkptdArchiveAction(data.SourceFolderId!.Value, _api, data.FolderName);
                case EkptdAction.CreateFolder:
                    return new EkptdCreateFolderAction(data.SourceFolderId!.Value, data.NewFolderName, _api);
                default: throw new NotImplementedException();
            }
        }
    }
}
