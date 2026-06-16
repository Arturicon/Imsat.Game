using Imsat.Game.Server.WebApi.DTOs;
using Imsat.Vtd.NodeJsNative;
using Imsat.Vtd.NodeJsNative.Model;
using Imsat.Vtd.NodeJsNative.Stuff;
using Microsoft.AspNetCore.Components.Forms;
using System.Collections.Generic;

namespace Imsat.Game.Server.Model.ProxyEkptd
{
    class ProxyEkptdDirectory
    {
        private readonly NativeObjectsStorage _storage;
        private readonly NodeJsNativeVtdApi _api;
        private readonly int _id;

        private ProxyEkptdDirectory(NodeJsNativeVtdApi api, NativeObjectsStorage storage, int folderId)
        {
            _id = folderId;
            _storage = storage;
            _api = api;
        }

        public NativeObjectRecord Value => _storage.GetRecord(_id);
        public IEnumerable<ProxyEkptdDirectory> ChildFolders =>
            _storage.GetChildren(Value.ObjectId).Select(x => Create(_api, x)).Where(x => x.Value.Deleted == 0).ToArray();
        public static ProxyEkptdDirectory? Create(NodeJsNativeVtdApi api, int folderId)
        {
            var storage = GreateStorage(api).Result;
            if(storage.GetRecord(folderId) is null)
                return null;
            return new ProxyEkptdDirectory(api, storage, folderId);
        }
        public static async Task<ProxyEkptdDirectory> AddNewDirectory(NodeJsNativeVtdApi api, int parentId, string name, NativeObjectType type)
        {
            var newFolderId = (await api.V0AddObject(parentId, name, type)).Value;
            return ProxyEkptdDirectory.Create(api, newFolderId);
        }
        public async Task<ProxyEkptdDirectory> AddNewSubDirectory(string name, NativeObjectType type)
        {
            return await ProxyEkptdDirectory.AddNewDirectory(_api, _id, name, type);
            //var newFolderId = (await _api.V0AddObject(Value.ObjectId, name, type)).Value;
            //return ProxyEkptdDirectory.Create(_api, newFolderId);
        }

        public async Task<ApiCallResult> AddCopyOfFolderToArchive(string archiveName, int archiveId)
        {
            var originFolder = ProxyEkptdDirectory.Create(_api, _id);
            var copyFolderName = !string.IsNullOrEmpty(archiveName) ? archiveName : $"{originFolder.Value.Name} {DateTime.Now:g}";
            var copyFolder = await ProxyEkptdDirectory.AddNewDirectory(_api, archiveId, copyFolderName, originFolder.Value.NativeObjectType);

            foreach (var folder in originFolder.ChildFolders)
            {
                var subFolder = await ProxyEkptdDirectory.AddNewDirectory(_api, copyFolder.Value!.ObjectId, folder.Value!.Name, folder.Value.NativeObjectType);
                var docs = await folder.GetDocuments(Vtd.NodeJsNative.DocumentState.Working);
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


        public async Task<IEnumerable<ProxyEkptdDocument>> GetDocuments(Vtd.NodeJsNative.DocumentState state)
        {
            return (await _api.V0GetDocuments(_id, state)).Value.Select(x => ProxyEkptdDocument.CreateProxyDocument(x, _api));
        }
        public async Task<ProxyEkptdDocument?> GetDocument(Vtd.NodeJsNative.DocumentState state, string name)
        {
            var docs = await GetDocuments(state);
            return docs.FirstOrDefault(x => x.Value.Name == name);
        }
        public static async Task<NativeObjectsStorage> GreateStorage(NodeJsNativeVtdApi api)
        {
            var objectsResponsee = await api.V0GetObjects();
            var storage = NativeObjectsStorage.Create(objectsResponsee.Value);
            return storage;
        }
        public async Task<ProxyEkptdDocument> AddDocumentAsync(string docName)
        {
            var newDocId = (await _api.V0AddDocument(_id, docName, DocumentType.MountingUdxScheme)).Value;
            var newDoc = (await _api.V0GetDocuments(_id, Vtd.NodeJsNative.DocumentState.Working)).Value.FirstOrDefault(x => x.ObjectId == newDocId);
            return ProxyEkptdDocument.CreateProxyDocument(newDoc, _api);
        }

        /// <summary>
        /// Удаление директории осуществляется путем переноса всей ее документов в корзину
        /// </summary>
        /// <returns></returns>
        public async Task<ApiCallResult> Delete()
        {
            var documents = await GetDocuments(Vtd.NodeJsNative.DocumentState.Working);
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
