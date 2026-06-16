using Imsat.Vtd.NodeJsNative.Stuff;

namespace Imsat.Game.Server.Model.EkptdActions
{
    public interface IEkptdAction
    {
        Task<ApiCallResult> Execute(); 
    }
}
