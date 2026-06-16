using Imsat.Game.DTO.OrderRules;
using Imsat.Game.WpfPresentation.Utilities;
using Imsat.Vtd.NodeJsNative.Stuff;
using System.Threading.Tasks;

namespace Imsat.Game.WpfPresentation.Services.Interfaces
{
    public interface IGlobalRulesService
    {
        Task<OrderRulesDto> GetGlobalRules();
        Task<OrderRulesDto> GetGlobalRulesDefault();
        Task<OkSetRulesDto> SetGlobalRules(OrderRulesDto value);
    }
}
