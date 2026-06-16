using Imsat.Game.Server.Model.ProxyEkptd;
using Imsat.Game.Server.Services;
using Imsat.Game.Server.Services.Implementation;
using Imsat.Game.Server.Settings;
using Imsat.Vtd.NodeJsNative;
using Imsat.Vtd.NodeJsNative.Model;
using Imsat.Vtd.NodeJsNative.Stuff;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;

namespace Imsat.Game.Server.Model.GameStorage
{
    public class EKPTDBaseStructureManager
    {
        private readonly WebNodeJsVtdApi _nodeJsVtdApi;
        private readonly CommonSettings _commonSettings;
        private readonly TokenReaderService _tokenReader;

        public EKPTDBaseStructureManager(WebNodeJsVtdApi nodeJsVtdApi, CommonSettings commonSettings, TokenReaderService tokenReader)
        {
            _nodeJsVtdApi = nodeJsVtdApi;
            _commonSettings = commonSettings;
            _tokenReader = tokenReader;
        }


        public async Task<ApiCallResult<EKPTDBaseStructure>> GetEKPTDBaseStructure()
        {
            //var accessToken = _tokenReader.GetAccessToken();
            var nodeJsApi = await _nodeJsVtdApi.Connect(_commonSettings.VtdAddress, _commonSettings.VtdPort, _commonSettings.DbSchema);
            //var loginResult = await _nodeJsVtdApi.Login(accessToken);
            var loginResult = await _nodeJsVtdApi.Authorize("Artur", "123qweASD!"); //todo change to accessToken
            if (!loginResult)
                return ApiCallResult.CreateError<EKPTDBaseStructure>("Authorize in ekptd failed");
            var res = await StructureIdentification(nodeJsApi);
            if (!res.IsSuccess)
            {
                throw new Exception("Can't identify ekptd structure");
            }
            if (!res.Value)
            {
                return await CreateStructure(nodeJsApi);
            }
            return await ReadStructure(nodeJsApi);
        }
        public async Task<ApiCallResult<bool>> StructureIdentification(NodeJsNativeVtdApi nodeJsApi)
        {
            try
            {
                var objectsResponsee = await nodeJsApi.V0GetObjects();
                var gameWorkArea = objectsResponsee.Value.Where(x => x.Deleted == 0).FirstOrDefault(x => x.Name == EKPTDBaseStructure.MainAreaName);
                if (gameWorkArea is null)
                    return ApiCallResult.CreateSuccess(false);
                return ApiCallResult.CreateSuccess(true);
            }
            catch (Exception ex)
            {
                return ApiCallResult.CreateError<bool>(ex.ToString());
            }

        }

        public async Task<ApiCallResult<EKPTDBaseStructure>> CreateStructure(NodeJsNativeVtdApi nodeJsApi)
        {
            var mainAreaId = await nodeJsApi.V0AddObject(0, EKPTDBaseStructure.MainAreaName, NativeObjectType.Shch);
            if (!mainAreaId.IsSuccess)
                return ApiCallResult.CreateError<EKPTDBaseStructure>("Can't create main area");
            var mainArea = ProxyEkptdDirectory.Create(nodeJsApi, mainAreaId.Value);
            if (mainArea is null)
                return ApiCallResult.CreateError<EKPTDBaseStructure>("Can't find main area");
            var gameArea = await mainArea.AddNewSubDirectory("Game_Area", NativeObjectType.Shch);
            var commonArea = await mainArea.AddNewSubDirectory("Common_Area", NativeObjectType.Shch);
            var setttingsFolder = await commonArea.AddNewSubDirectory("Settings", NativeObjectType.Folder);
            var userVsGameFolder = await commonArea.AddNewSubDirectory("UserVsGame_Folder", NativeObjectType.Folder);
            var userVsGameDoc = await userVsGameFolder.AddDocumentAsync("New Document");
            var userVsGamePage = await userVsGameDoc.AddListAsync("userVsGameNote.json", new byte[0], PageType.File);

            var structure = new EKPTDBaseStructure(gameArea.Value.ObjectId, userVsGameDoc.Value.ObjectId, userVsGamePage.Value);
            return ApiCallResult.CreateSuccess(structure);
        }

        public async Task<ApiCallResult<EKPTDBaseStructure>> ReadStructure(NodeJsNativeVtdApi nodeJsApi)
        {
            try
            {
                var objectsResponsee = await nodeJsApi.V0GetObjects();
                var gameArea = objectsResponsee.Value.Where(x => x.Deleted == 0).FirstOrDefault(x => x.Name == "Game_Area");
                var userVsGame_Folder = objectsResponsee.Value.Where(x => x.Deleted == 0).FirstOrDefault(x => x.Name == "UserVsGame_Folder");
                if (userVsGame_Folder is null || gameArea is null)
                {
                    return ApiCallResult.CreateError<EKPTDBaseStructure>($"cant read ekptd structure");
                }
                var userVsGame_FolderProxy = ProxyEkptdDirectory.Create(nodeJsApi, userVsGame_Folder.ObjectId);
                var userVsGameDoc = userVsGame_FolderProxy.GetDocuments(Vtd.NodeJsNative.DocumentState.Working).Result.First();
                var userVsGamePage = userVsGameDoc.GetLists().Result.First();

                var structure = new EKPTDBaseStructure(gameArea.ObjectId, userVsGameDoc.Value.ObjectId, userVsGamePage.Value.ObjectId);
                return ApiCallResult.CreateSuccess(structure);
            }
            catch (Exception ex)
            {
                return ApiCallResult.CreateError<EKPTDBaseStructure>(ex.Message);
            }

        }
    }
}

