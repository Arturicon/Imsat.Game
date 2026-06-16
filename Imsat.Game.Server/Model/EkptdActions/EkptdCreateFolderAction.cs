using Imsat.Game.Server.Model.ProxyEkptd;
using Imsat.Vtd.NodeJsNative;
using Imsat.Vtd.NodeJsNative.Model;
using Imsat.Vtd.NodeJsNative.Stuff;

namespace Imsat.Game.Server.Model.EkptdActions
{
    public class EkptdCreateFolderAction : IEkptdAction
    {
        private readonly int _parentId;
        private readonly string _newFolderName;
        private readonly NodeJsNativeVtdApi _api;
        private readonly NativeObjectType _type;

        public EkptdCreateFolderAction(int parentId, string newFolderName, NodeJsNativeVtdApi api, NativeObjectType type = NativeObjectType.Shch)
        {
            _parentId = parentId;
            _newFolderName = newFolderName;
            _api = api;
            _type = type;
        }

        async Task<ApiCallResult> IEkptdAction.Execute()
        {
            try
            {
                if (string.IsNullOrEmpty(_newFolderName))
                    throw new Exception("Имя папки не выбрано");
                var parentFolder = ProxyEkptdDirectory.Create(_api, _parentId);
                var result = await parentFolder.AddNewSubDirectory(_newFolderName, _type);
                return ApiCallResult.CreateSuccess();
            }
            catch (Exception ex)
            {
                return ApiCallResult.CreateError(ex.Message);
            }
        }
    }
}
