using Imsat.Game.DTO.OrderRules;
using Imsat.Game.WpfPresentation.Services.Interfaces;
using Imsat.Game.WpfPresentation.Utilities;
using Imsat.Game.WpfPresentation.ViewModel;
using Imsat.Vtd.NodeJsNative.Stuff;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Imsat.Game.WpfPresentation.Services
{
    public class GlobalRulesLocal : IGlobalRulesService
    {
        private readonly AppSettingsViewModel _settings;
        private static string _version = "none";

        public GlobalRulesLocal(AppSettingsViewModel settings)
        {
            _settings = settings;
            _version = DateTime.UtcNow.ToString();
        }
        public Task<OrderRulesDto> GetGlobalRules()
        {
            var dto = new OrderRulesDto()
            {
                Version = _version,
                //BlockContext = TrainPatternsCatalog.Instance.BlockContext.Clone(),
                //Conditions = TrainPatternsCatalog.Instance.Conditions.Select(x=>x.Clone()).ToArray()
            };
            return Task.FromResult(dto);            
        }

        public Task<OrderRulesDto> GetGlobalRulesDefault()
        {
            var dto = new OrderRulesDto()
            {
                Version = _version,
                //BlockContext = TrainPatternsCatalog.Default.BlockContext.Clone(),
                //Conditions = TrainPatternsCatalog.Default.Conditions.Select(x => x.Clone()).ToArray()
            };
            return Task.FromResult(dto);
        }

        public Task<OkSetRulesDto> SetGlobalRules(OrderRulesDto value)
        {
            //TrainPatternsCatalog.Initialize(new TrainPatternsCatalog() { BlockContext = value.BlockContext, Conditions = value.Conditions.ToList() });
            _settings.DoSave();
            _version = DateTime.UtcNow.ToString();
            return Task.FromResult(new OkSetRulesDto() { Version = _version });
        }
    }
}
