namespace Imsat.Game.DTO.OrderRules
{
    public interface IOrderRuleBuilder
    {
        IOrderRuleBuilder BeginSerial(bool optional=false, bool isActive=true);
        IOrderRuleBuilder BeginOrGroup(bool optional=false, bool isActive = true);
        IOrderRuleBuilder EndGroup();        
        IOrderRuleBuilder End();
        IOrderRuleBuilder Op(OperationType operation, bool optional=false, bool isActive = true);
        IOrderRuleBuilder BlockRef(string name, bool isActive = true);
        IOrderRuleBuilder BeginSerialAnyOrder(bool optional=false, bool isActive = true);        
    }
}
