
using System.Collections.Generic;
using Imsat.Game.DTO;
using Imsat.Game.DTO.OrderRules;

namespace Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns
{
    public class OrderRuleCyclicBlockValidator : IOrderRuleBuilder
    {
        public OrderRuleCyclicBlockValidator(OrderRuleBlockContext context = null, bool isValidateInactive = false)
        {
            _blockContext = context ?? new OrderRuleBlockContext();
            _isValidateInactive = isValidateInactive;
        }
        private readonly OrderRuleBlockContext _blockContext;
        private readonly bool _isValidateInactive;

        public IOrderRuleBuilder BeginSerial(bool optional = false, bool isActive = true)=> isActive?(IOrderRuleBuilder)this: new NotActiveGroupBuilder(this);

        public IOrderRuleBuilder BeginOrGroup(bool optional = false, bool isActive = true) => isActive ? (IOrderRuleBuilder)this : new NotActiveGroupBuilder(this);

        HashSet<string> _usedBlocks = new HashSet<string>();
        public bool IsValid { get; private set; } = true;
        public IOrderRuleBuilder BlockRef(string name, bool isActive = true)
        {
            if (!isActive) return this;
            if (_usedBlocks.Contains(name))
            {
                IsValid = false;
                return this;
            };
            _usedBlocks.Add(name);

            _blockContext.Invoke(this, name);
            _usedBlocks.Remove(name);
            return this;
        }


        public IOrderRuleBuilder End() => this;
        public IOrderRuleBuilder EndGroup()=> this;
        public IOrderRuleBuilder Op(OperationType operation, bool optional = false, bool isActive = true) => isActive ? (IOrderRuleBuilder)this : new NotActiveGroupBuilder(this);
        public IOrderRuleBuilder BeginSerialAnyOrder(bool optional = false, bool isActive = true) => isActive ? (IOrderRuleBuilder)this : new NotActiveGroupBuilder(this);

    }

}
