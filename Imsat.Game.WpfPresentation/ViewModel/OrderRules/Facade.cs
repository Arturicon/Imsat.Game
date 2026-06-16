using Imsat.Game.DTO.OrderRules;

namespace Imsat.Game.WpfPresentation.ViewModel.OrderRules
{
    public static class Facade
    {
        public static AbstractRuleViewModel Clone(this AbstractRuleViewModel item)
        {
            var b = new OrderRuleViewModelFormat.Builder();
            new OrderRuleViewModelFormat.Director(item, b).Compute();
            return b.Result;
        }
        public static AbstractRuleViewModel ToViewModel(this OrderRuleModel model)
        {
            var b = new OrderRuleViewModelFormat.Builder();
            new OrderRuleJsonFormat.Director(model, b).Compute();
            return b.Result;
        }
    }

}
