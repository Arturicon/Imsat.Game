namespace Imsat.Game.DTO.OrderRules
{
    public class OrderRulesDto
    {
        public string Version { get; set; }
        public OrderRuleCondition[] Conditions { get; set; } = new OrderRuleCondition[0];
        public OrderRuleBlockContext BlockContext { get; set; }
    }
}
