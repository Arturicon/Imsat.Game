using System;
using System.Collections.Generic;


namespace Imsat.Game.DTO.OrderRules
{
    public class OrderRuleGroupsRecorder : IOrderRuleBuilder
    {
        public OrderRuleGroupsRecorder(Func<OrderRuleGroupsRecorder,IOrderRuleBuilder> end)
        {
            _end = end;
        }
        public readonly List<OrderRuleActionsRecorder> Entries = new List<OrderRuleActionsRecorder>();
        private readonly Func<OrderRuleGroupsRecorder,IOrderRuleBuilder> _end;

        private OrderRuleActionsRecorder Last => Entries.Count == 0 ? null : Entries[Entries.Count - 1];
        private int _blockRef = 0;
        private IOrderRuleBuilder NewEntry()
        {
            var entry = new OrderRuleActionsRecorder();
            Entries.Add(entry);
            return entry;
        }
        private IOrderRuleBuilder HandleOpenGroup()
            => _blockRef++ == 0 ? NewEntry() : Last;
        private IOrderRuleBuilder HandleItem()
            => _blockRef == 0 ? NewEntry() : Last;
        public IOrderRuleBuilder EndGroup()
        {
            if (_blockRef-- == 0) return _end(this);
            Last.EndGroup();
            return this;
        }   
        public IOrderRuleBuilder BeginSerial(bool optional = false, bool isActive = true)
        {
            HandleOpenGroup().BeginSerial(optional,isActive);
            return this;
        }
        

        public IOrderRuleBuilder BeginSerialAnyOrder(bool optional = false, bool isActive = true)
        {
            HandleOpenGroup().BeginSerialAnyOrder(optional,isActive);
            return this;
        }

        public IOrderRuleBuilder BeginOrGroup(bool optional = false, bool isActive = true)
        {
            HandleOpenGroup().BeginOrGroup(optional, isActive);
            return this;
        }
        // ----> дальше отсюда
        public IOrderRuleBuilder BlockRef(string name, bool isActive = true)
        {
            HandleItem().BlockRef(name, isActive);
            return this;
        }
        

        public IOrderRuleBuilder End() => throw new InvalidOperationException();

        

        public IOrderRuleBuilder Op(OperationType operation, bool optional = false, bool isActive = true)
        {
            HandleItem().Op(operation, optional, isActive);
            return this;
        }        
    }

}
