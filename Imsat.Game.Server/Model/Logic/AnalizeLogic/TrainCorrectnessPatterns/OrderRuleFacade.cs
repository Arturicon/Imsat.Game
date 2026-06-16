using Imsat.Game.DTO.OrderRules;

namespace Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns
{
    public static class OrderRuleFacade
    {
        public static string ToRegexPattern(this OrderRuleModel model,OrderRuleBlockContext blockContext = null, bool addBeginEndSymbols = true)
        {
            var b = new OrderRuleRegexBuilder(blockContext, addBeginEndSymbols);
            new OrderRuleJsonFormat.Director(model, b).Compute();
            return b.Pattern;
        }
        public static bool ValidateCyclicBlockRef(this OrderRuleModel model, OrderRuleBlockContext blockContext = null)
        {
            var b = new OrderRuleCyclicBlockValidator(blockContext);
            new OrderRuleJsonFormat.Director(model, b).Compute();
            return b.IsValid;
        }        
    }
}
