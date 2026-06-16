using Imsat.Game.DTO;
using Imsat.Game.DTO.OrderRules;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Imsat.Game.WpfPresentation.ViewModel.OrderRules
{
    public static class OrderRuleViewModelFormat
    {
        public class Builder : IOrderRuleBuilder
        {
            private Stack<GroupViewModel> _group = new Stack<GroupViewModel>();
            private GroupViewModel Current => _group.Count == 0 ? null : _group.Peek();
            public AbstractRuleViewModel Result { get; private set; }
            private List<AbstractRuleViewModel> _root = new List<AbstractRuleViewModel>();

            private IOrderRuleBuilder Add(AbstractRuleViewModel item)
            {
                if (null == Current)
                    _root.Add(item);
                else Current.AddRule(item);
                if (item is GroupViewModel group)
                    _group.Push(group);
                return this;
            }
            public IOrderRuleBuilder BeginSerial(bool optional = false,bool isActive = true)
                => Add(new GroupViewModel {Type=GroupType.Serial, Optional = optional, IsActive = isActive });

            public IOrderRuleBuilder BeginOrGroup(bool optional = false, bool isActive = true)
                => Add(new GroupViewModel { Type = GroupType.Or, Optional = optional , IsActive = isActive });
            public IOrderRuleBuilder BeginSerialAnyOrder(bool optional = false, bool isActive = true)
                => Add(new GroupViewModel { Type = GroupType.SerialAnyOrder, Optional = optional, IsActive = isActive });

            public IOrderRuleBuilder BlockRef(string name, bool isActive = true)
                => Add(new BlockRefViewModel { Name = name,IsActive=isActive });


            public IOrderRuleBuilder End()
            {
                switch (_root.Count)
                {
                    case 0: break;
                    case 1: Result = _root[0]; break;
                    default: Result = new GroupViewModel() { Type = GroupType.Serial }.Init(_root.ToList()); break;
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
                return Add(new OperationRuleViewModel { Type = OperationTypeViewModel.Get(operation), Optional = optional, IsActive = isActive });
            }


        }


        public class Director
        {
            private readonly AbstractRuleViewModel? _root;
            private readonly IOrderRuleBuilder _builder;
            private readonly bool _autoEnd;

            public Director(AbstractRuleViewModel? root, IOrderRuleBuilder builder, bool autoEnd = true)
            {
                _root = root;
                _builder = builder;
                _autoEnd = autoEnd;
            }
            private void End(IOrderRuleBuilder builder)
            {
                if (_autoEnd) builder.End();
            }
            public void Compute()
            {
                if (null == _root)
                {
                    End(_builder);
                    return;
                }
                IOrderRuleBuilder b = _builder;
                if (_root is GroupViewModel g && g.Type==GroupType.Serial && !g.Optional)
                {
                    foreach (var item in g.Rules.OfType<AbstractRuleViewModel>()) b = Process(item, b);
                }
                else b = Process(_root, b);
                End(b);
            }
            private static IOrderRuleBuilder Process(AbstractRuleViewModel item, IOrderRuleBuilder builder)
            {
                if(!item.IsActive) return builder;
                switch (item)
                {
                    case GroupViewModel x:
                        {
                            switch ((GroupType)x.Type)
                            {
                                case GroupType.Serial:
                                    builder = builder.BeginSerial(x.Optional,x.IsActive);
                                    foreach (var xx in x.Rules.OfType<AbstractRuleViewModel>()) builder = Process(xx, builder);
                                    return builder.EndGroup();
                                case GroupType.Or:
                                    builder = builder.BeginOrGroup(x.Optional, x.IsActive);
                                    foreach (var xx in x.Rules.OfType<AbstractRuleViewModel>()) builder = Process(xx, builder);
                                    return builder.EndGroup();
                                case GroupType.SerialAnyOrder:
                                    builder = builder.BeginSerialAnyOrder(x.Optional, x.IsActive);
                                    foreach (var xx in x.Rules.OfType<AbstractRuleViewModel>()) builder = Process(xx, builder);
                                    return builder.EndGroup();
                                default: throw new NotSupportedException();
                            }
                        }
                    case OperationRuleViewModel x:
                        if(null== x.Type.Value) return builder;

                        return builder.Op(x.Type.Value.Value, x.Optional, x.IsActive);
                    case BlockRefViewModel x:
                        return builder.BlockRef(x.Name, x.IsActive);

                    default: throw new NotSupportedException();

                }
            }
        }
    }

}
