namespace Imsat.Game.DTO.OrderRules
{
    public abstract class OrderRuleBuilderTransparent : IOrderRuleBuilder
    {
        protected virtual IOrderRuleBuilder BeginGroup(bool optional = false, bool isActive = true)
        {
            return this;
        }
        public virtual IOrderRuleBuilder BeginSerial(bool optional = false, bool isActive = true)
            => BeginGroup(optional, isActive);
        

        public virtual IOrderRuleBuilder BeginSerialAnyOrder(bool optional = false, bool isActive = true)
            => BeginGroup(optional, isActive);

        public virtual IOrderRuleBuilder BeginOrGroup(bool optional = false, bool isActive = true)
            => BeginGroup(optional, isActive);

        public virtual IOrderRuleBuilder BlockRef(string name, bool isActive = true)
        {
            return this;
        }

        public virtual IOrderRuleBuilder End()
        {
            return this;
        }

        public virtual IOrderRuleBuilder EndGroup()
        {
            return this;
        }

        public virtual IOrderRuleBuilder Op(OperationType operation, bool optional = false, bool isActive = true)
        {
            return this;
        }
    }

}
