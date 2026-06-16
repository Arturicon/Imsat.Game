using Imsat.Game.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using static Imsat.Game.DTO.OrderRules.OrderRuleModel;


namespace Imsat.Game.DTO.OrderRules
{
    public static class OrderRuleJsonFormat
    {
        public class Builder : IOrderRuleBuilder
        {
            private Stack<Group> _group = new Stack<Group>();
            private Group Current => _group.Count == 0 ? null : _group.Peek();
            public OrderRuleModel Result { get; set; }
            private List<OrderRuleModel> _root = new List<OrderRuleModel>();

            private IOrderRuleBuilder Add(OrderRuleModel item)
            {
                if (null == Current)
                    _root.Add(item);
                else Current.Children.Add(item);
                if (item is OrderRuleModel.Group group)
                    _group.Push(group);
                return this;
            }
            public IOrderRuleBuilder BeginSerial(bool optional = false, bool isActive = true)
                => Add(new Serial { Optional = optional, IsActive = isActive });

            public IOrderRuleBuilder BeginOrGroup(bool optional = false, bool isActive = true)
                => Add(new Or { Optional = optional, IsActive = isActive });
            public IOrderRuleBuilder BeginSerialAnyOrder(bool optional = false, bool isActive = true)
                => Add(new SerialAnyOrder { Optional = optional, IsActive = isActive });

            public IOrderRuleBuilder BlockRef(string name, bool isActive = true)
                => Add(new BlockRef { Name = name, IsActive = isActive });


            public IOrderRuleBuilder End()
            {
                switch (_root.Count)
                {
                    case 0: break;
                    case 1: Result = _root[0]; break;
                    default: Result = new Serial() { Children = _root.ToList() }; break;
                }
                return this;
            }

            public IOrderRuleBuilder EndGroup()
            {
                var group = _group.Pop();
                if (_group.Count == 0)
                    Result = group;
                return this;
            }

            public IOrderRuleBuilder Op(OperationType operation, bool optional = false, bool isActive = true)
            {
                return Add(new Operation { OperationType = operation, Optional = optional, IsActive = isActive });
            }            

            
        }

        public class Director
        {
            private readonly OrderRuleModel _root;
            private readonly IOrderRuleBuilder _builder;
            private readonly bool _autoEnd;

            public Director(OrderRuleModel root, IOrderRuleBuilder builder, bool autoEnd = true)
            {
                _root = root;
                _builder = builder;
                _autoEnd = autoEnd;
            }
            private void End(IOrderRuleBuilder builder)
            {
                if(_autoEnd) builder.End();
            }
            public void Compute()
            {
                if (null == _root || !_root.IsActive)
                {
                    End(_builder);
                    return;
                }
                IOrderRuleBuilder b = _builder;
                if (_root is Serial and && !and.Optional && and.Children.Count>0)
                {
                    foreach (var item in and.Children) b=Process(item,b);
                }
                else b=Process(_root, b);
                End(b);
            }
            private static IOrderRuleBuilder Process(OrderRuleModel item,IOrderRuleBuilder builder)
            {
                switch (item)
                {
                    case Serial x:
                        builder= builder.BeginSerial(x.Optional, x.IsActive);
                        foreach (var xx in x.Children) builder=Process(xx, builder);
                        return builder.EndGroup();
                    case Or x:
                        builder = builder.BeginOrGroup(x.Optional, x.IsActive);
                        foreach (var xx in x.Children) builder = Process(xx, builder);
                        return builder.EndGroup();
                    case SerialAnyOrder x:
                        builder = builder.BeginSerialAnyOrder(x.Optional, x.IsActive);
                        foreach (var xx in x.Children) builder = Process(xx, builder);
                        return builder.EndGroup();
                    case Operation x:
                        return builder.Op(x.OperationType, x.Optional, x.IsActive);
                    case BlockRef x:
                        return builder.BlockRef(x.Name, x.IsActive);
                    
                    default: throw new NotSupportedException();
                        
                }
            }
        }
    }


}
