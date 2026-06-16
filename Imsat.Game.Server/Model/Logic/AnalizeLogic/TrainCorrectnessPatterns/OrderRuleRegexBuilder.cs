using ashapes;
using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Imsat.Game.DTO.OrderRules;
using static Imsat.Game.DTO.OrderRules.OrderRuleJsonFormat;
using static Imsat.Game.DTO.OrderRules.OrderRuleModel;

namespace Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns
{
    public class OrderRuleRegexBuilder : IOrderRuleBuilder
    {
        public OrderRuleRegexBuilder(OrderRuleBlockContext context=null, bool addBeginEndSymbols = true)
        {
            _blockContext = context ?? new OrderRuleBlockContext();
            _addBeginEndSymbols = addBeginEndSymbols;
            _builder = new StringBuilder(_addBeginEndSymbols ? "^" : "");
        }
        private readonly OrderRuleBlockContext _blockContext;
        private readonly bool _addBeginEndSymbols;
        private readonly StringBuilder _builder;
        private Stack<GroupState> _openedGroups = new Stack<GroupState>(new[] {GroupState.Empty});

        private GroupState Group => _openedGroups.Peek();

        private class GroupState
        {
            public static GroupState Empty { get; } = new GroupState(string.Empty, x => { }) { FlowContext = StateContext.And};
            public GroupState(string opSeparator, Action<OrderRuleRegexBuilder> endAction)
                : this((b, s) =>
                {
                    if (!s.IsEmpty) b._builder.Append(opSeparator);
                    s.IsEmpty = false;
                    return b;
                }, endAction)
            { }
            
            public GroupState(Func<OrderRuleRegexBuilder, GroupState, IOrderRuleBuilder> newEntry, Action<OrderRuleRegexBuilder> endAction)
            {
                _newEntry = newEntry;
                EndAction = endAction;
            }
            private Func<OrderRuleRegexBuilder, GroupState, IOrderRuleBuilder> _newEntry;
            public IOrderRuleBuilder NewEntry(OrderRuleRegexBuilder builder)
                => _newEntry(builder, this);
                        
            private bool IsEmpty { get; set; } = true;
            public Action<OrderRuleRegexBuilder> EndAction { get; private set; }
            public StateContext FlowContext { get; set; }
        }
        private enum StateContext
        {
            Undefined,
            And,
            AndOptional            
        }
        public Regex Result { get; private set; }
        public string Pattern=>_builder.ToString();
        private void Append(string value)=>_builder.Append(value);
        private IOrderRuleBuilder AppendOperation(string value)
        {
            Group.NewEntry(this);
            Append(value);            
            return this;
        }
        private string GetKey(OperationType operation)
        {
            switch (operation)
            {
                case OperationType.Arrival: return OperationKeys.FromType<ArrivalOperation>();
                case OperationType.Departure: return OperationKeys.FromType<DepartureOperation>();
                case OperationType.Fixation: return OperationKeys.FromType<FixationOperation>();
                case OperationType.ReduceBrake: return OperationKeys.FromType<ReduceBrakeOperation>();
                case OperationType.TechService: return OperationKeys.FromType<TechServiceOperation>(); ;
                case OperationType.LocoCrewArrival: return OperationKeys.FromType<LocoCrewArrivalOperation>();
                case OperationType.LocomotiveTechService: return OperationKeys.FromType<LocomotiveTechServiceOperation>();
                case OperationType.ChangingCrew: return OperationKeys.FromType<ChangingCrewOperation>();
                case OperationType.Snowplow: return OperationKeys.FromType<SnowplowOperation>();
                case OperationType.TechServicePath: return OperationKeys.FromType<TechServicePathOperation>();
                case OperationType.TrainMark: return OperationKeys.FromType<TrainMarkOperation>();
                case OperationType.Uncoupling: return OperationKeys.FromType<UncouplingOperation>();
                case OperationType.CommercialInspection: return OperationKeys.FromType<CommercialInspectionOperation>();
                case OperationType.ShuntingWork: return OperationKeys.FromType<ShuntingWorkOperation>();
                case OperationType.AcceptanceAndDelivery: return OperationKeys.FromType<AcceptanceAndDeliveryOperation>();
                case OperationType.Unloading: return OperationKeys.FromType<UnloadingOperation>();
                case OperationType.Loading: return OperationKeys.FromType<LoadingOperation>();
                case OperationType.UncouplingShunting: return OperationKeys.FromType<UncouplingShuntingOperation>();
                case OperationType.Downtime: return OperationKeys.FromType<DowntimeOperatin>();
                default: throw new ArgumentException("not supported operation type", nameof(operation));
            }
        }        
        public IOrderRuleBuilder Op(OperationType operation, bool optional = false, bool isActive = true)
        {
            if (!isActive) return this;
            AppendOperation(GetKey(operation));
            if (optional) Append("?");
            return this;            
        }
        

        public IOrderRuleBuilder BeginSerial(bool optional = false, bool isActive = true)
        {
            if (!isActive) return new NotActiveGroupBuilder(this);
            bool sameContext = Group.FlowContext == StateContext.And && !optional;
            
            if(!sameContext) AppendOperation("(");
            if (optional) _openedGroups.Push(new GroupState("", x => x.Append(sameContext?"":")?")));
            else _openedGroups.Push(new GroupState("", x => x.Append(sameContext?"":")")) { FlowContext = StateContext.And });           
            return this;
        }

        public IOrderRuleBuilder BeginOrGroup(bool optional=false, bool isActive = true)
        {
            if (!isActive) return new NotActiveGroupBuilder(this);
            AppendOperation("(");            
            if (optional) _openedGroups.Push(new GroupState("|",x=>x.Append(")?")));
            else _openedGroups.Push(new GroupState("|", x => x.Append(")")));
            return this;
        }

        public IOrderRuleBuilder End()
        {
            if(_addBeginEndSymbols) Append("$");
            Result = new Regex(_builder.ToString(),RegexOptions.Compiled);
            return this;
        }

        public IOrderRuleBuilder EndGroup()
        {
            _openedGroups.Pop().EndAction(this);            
            return this;
        }

        public IOrderRuleBuilder BlockRef(string name, bool isActive = true)
            => _blockContext.Invoke(this, name);
        
        public static List<List<T>> GetAllCombinations<T>(IList<T> arr, List<List<T>> list = null, List<T> current = null)
        {
            if (list == null) list = new List<List<T>>();
            if (current == null) current = new List<T>();
            if (arr.Count == 0) //если все элементы использованы, выводим на консоль получившуюся строку и возвращаемся
            {
                list.Add(current);
                return list;
            }
            for (int i = 0; i < arr.Count; i++) //в цикле для каждого элемента прибавляем его к итоговой строке, создаем новый список из оставшихся элементов, и вызываем эту же функцию рекурсивно с новыми параметрами.
            {
                List<T> lst = new List<T>(arr);
                lst.RemoveAt(i);
                var newlst = new List<T>(current)
                {
                    arr[i]
                };
                GetAllCombinations(lst, list, newlst);
            }
            return list;
        }
        public IOrderRuleBuilder BeginSerialAnyOrder(bool optional = false, bool isActive = true)
        {
            if (!isActive) return new NotActiveGroupBuilder(this);
            return new OrderRuleGroupsRecorder(x =>
            {

                switch (x.Entries.Count)
                {
                    case 0: return this;
                    case 1:
                        if (optional) Append("(");
                        x.Entries[0].Exec(this);
                        if (optional) Append(")?");
                        return this;
                    case 2:
                        return this.AnyOrderByLogicBlocks(x.Entries[0].Exec, x.Entries[1].Exec, optional);
                    default:
                        var comb = GetAllCombinations(x.Entries);

                        var b = (IOrderRuleBuilder)this;
                        b = b.BeginOrGroup(optional);
                        foreach (var c in comb)
                        {
                            b = b.BeginSerial();
                            foreach (var act in c)
                                b = act.Exec(b);
                            b = b.EndGroup();
                        }                        
                        return b.EndGroup();
                        //default:
                        //    var b = (IOrderRuleBuilder)this;
                        //    b=b.BeginAndGroup(optional);
                        //    for (var i = 0; i < x.Entries.Count; i++)
                        //    {
                        //        for (var j = 0; j < i; j++)
                        //            Append($"(?!\\{j + 1})");
                        //        b = b.BeginOrGroup();
                        //        foreach (var act in x.Entries)
                        //            b = act.Exec(b);
                        //        b = b.EndGroup();
                        //    }
                        //    return b.EndGroup();
                }                
            });
        }
    }
    internal class NotActiveGroupBuilder : OrderRuleBuilderTransparent
    {
        private readonly IOrderRuleBuilder _originalBuilder;

        public NotActiveGroupBuilder(IOrderRuleBuilder originalBuilder)
        {
            _originalBuilder = originalBuilder;
        }
        private int _groupCount;
        protected override IOrderRuleBuilder BeginGroup(bool optional = false, bool isActive = true)
        {
            _groupCount++;
            return base.BeginGroup(optional, isActive);
        }
        public override IOrderRuleBuilder EndGroup()
        {
            if (--_groupCount < 0) return _originalBuilder;
            return base.EndGroup();
        }
    }
}
