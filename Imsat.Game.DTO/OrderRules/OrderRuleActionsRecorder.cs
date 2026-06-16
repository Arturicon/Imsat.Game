using System;
using System.Collections.Generic;

namespace Imsat.Game.DTO.OrderRules
{
    public class OrderRuleActionsRecorder : IOrderRuleBuilder
    {

        public List<Func<IOrderRuleBuilder,IOrderRuleBuilder>> Actions { get; }=new List<Func<IOrderRuleBuilder, IOrderRuleBuilder>>();
        public IOrderRuleBuilder Exec(IOrderRuleBuilder builder)
        {
            var b=builder;
            foreach(var action in Actions)
                b = action(b);
            return b;
            
        }
        public IOrderRuleBuilder BeginSerial(bool optional = false, bool isActive = true)
        {
            Actions.Add(x=>x.BeginSerial(optional,isActive));
            return this;
        }

        public IOrderRuleBuilder BeginSerialAnyOrder(bool optional = false, bool isActive = true)
        {
            Actions.Add(x => x.BeginSerialAnyOrder(optional, isActive));
            return this;
        }

        public IOrderRuleBuilder BeginOrGroup(bool optional = false, bool isActive = true)
        {
            Actions.Add(x => x.BeginOrGroup(optional,isActive));
            return this;
        }

        public IOrderRuleBuilder BlockRef(string name, bool isActive = true)
        {
            Actions.Add(x => x.BlockRef(name,isActive));
            return this;
        }

        public IOrderRuleBuilder End()
        {
            Actions.Add(x => x.End());
            return this;
        }

        public IOrderRuleBuilder EndGroup()
        {
            Actions.Add(x => x.EndGroup());
            return this;
        }

        public IOrderRuleBuilder Op(OperationType operation, bool optional = false, bool isActive = true)
        {
            Actions.Add(x => x.Op(operation,optional, isActive));
            return this;
        }
    }

}
