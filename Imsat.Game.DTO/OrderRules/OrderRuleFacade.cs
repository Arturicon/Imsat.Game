namespace Imsat.Game.DTO.OrderRules
{
    public static class OrderRuleFacade
    { 
        public static OrderRuleModel Clone(this OrderRuleModel item)
        {
            var b = new OrderRuleJsonFormat.Builder();
            new OrderRuleJsonFormat.Director(item, b).Compute();            
            return b.Result;
        }
    }
}
