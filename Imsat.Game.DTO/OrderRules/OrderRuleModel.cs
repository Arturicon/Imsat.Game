using JsonSubTypes;
using Newtonsoft.Json.Converters;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.Json.Serialization;

namespace Imsat.Game.DTO.OrderRules
{
    [Newtonsoft.Json.JsonConverter(typeof(JsonSubtypes), "type")]
    [JsonSubtypes.KnownSubType(typeof(Or), nameof(Or))]
    [JsonSubtypes.KnownSubType(typeof(Serial), nameof(Serial))]
    [JsonSubtypes.KnownSubType(typeof(BlockRef), nameof(BlockRef))]
    [JsonSubtypes.KnownSubType(typeof(Operation), nameof(Operation))]
    [JsonSubtypes.KnownSubType(typeof(SerialAnyOrder), nameof(SerialAnyOrder))]
    [JsonPolymorphic(
        TypeDiscriminatorPropertyName = "type",
        IgnoreUnrecognizedTypeDiscriminators = true
        )]
    [JsonDerivedType(typeof(Or), nameof(Or))]
    [JsonDerivedType(typeof(Serial), nameof(Serial))]
    [JsonDerivedType(typeof(BlockRef), nameof(BlockRef))]
    [JsonDerivedType(typeof(Operation), nameof(Operation))]
    [JsonDerivedType(typeof(SerialAnyOrder), nameof(SerialAnyOrder))]
    public abstract class OrderRuleModel
    {
        public static implicit operator OrderRuleModel(OperationType operationType) => new Operation(operationType);
        public static implicit operator OrderRuleModel((OperationType operationType, bool optional) tuple)
            => new Operation(tuple.operationType, tuple.optional);
        public static implicit operator OrderRuleModel(string name) => new BlockRef(name);
        public static implicit operator OrderRuleModel(OptHelper<OperationType> operationType) => new Operation(operationType.Value,true);

        [JsonIgnore]
        [Newtonsoft.Json.JsonProperty("type")]
        public string Type { get
            {
                switch (this)
                {
                    case Or c: return nameof(Or);
                    case Serial c: return nameof(Serial);
                    case BlockRef c: return nameof(BlockRef);
                    case Operation c: return nameof(Operation);
                    case SerialAnyOrder c: return nameof(SerialAnyOrder);
                        default: throw new System.Exception();                    
                }
            }
        }

        public static OptHelper<OperationType> Optional(OperationType operationType) => new OptHelper<OperationType>(operationType);
        public class OptHelper<T>
        {
            public OptHelper(T value) => Value = value;
            public T Value { get; set; }
        }
        [DefaultValue(true)]
        [Newtonsoft.Json.JsonProperty(nameof(Optional), DefaultValueHandling = Newtonsoft.Json.DefaultValueHandling.Ignore)]
        public bool IsActive { get; set; } = true;

        public abstract class OptionalRule : OrderRuleModel
        {
            protected OptionalRule() { }
            protected OptionalRule(bool optional)
            {
                Optional = optional;
            }
            [Newtonsoft.Json.JsonProperty(nameof(Optional), DefaultValueHandling= Newtonsoft.Json.DefaultValueHandling.Ignore)]            
            public bool Optional { get; set; }
        }
        public abstract class Group : OptionalRule
        {
            protected Group() { }
            protected Group(bool optional, params OrderRuleModel[] children) : base(optional)
            {
                Children.AddRange(children);
            }
            public List<OrderRuleModel> Children { get; set; } = new List<OrderRuleModel>();            
        }
        public class SerialAnyOrder : Group
        {
            public SerialAnyOrder() { }
            public SerialAnyOrder(bool optional, params OrderRuleModel[] children) : base(optional, children) { }
            public SerialAnyOrder(params OrderRuleModel[] children) : this(false, children) { }
        }

        public class Or : Group
        {
            public Or() : base() { }
            public Or(bool optional, params OrderRuleModel[] children) : base(optional, children) { }
            public Or(params OrderRuleModel[] children) : this(false, children) { }
        }

        public class Serial : Group
        {
            public Serial() : base() { }
            public Serial(bool optional, params OrderRuleModel[] children) : base(optional, Flattern(children).ToArray()) { }
            public Serial(params OrderRuleModel[] children) : this(false, children)
            {
            }
            private static IEnumerable<OrderRuleModel> Flattern(IEnumerable<OrderRuleModel> items)
            {
                foreach (var item in items)
                {
                    if (item is Serial and && !and.Optional)
                    {
                        foreach(var item2 in Flattern(and.Children))
                            yield return item2;
                    }
                    else
                        yield return item;
                }
            }
        }

        public class BlockRef : OrderRuleModel
        {
            public BlockRef() { }
            public BlockRef(string name)
            {
                Name = name;
            }
            public string Name { get; set; }
        }

        public class Operation : OptionalRule
        {
            public Operation() { }
            public Operation(OperationType operationType, bool optional = false) : base(optional)
            {
                OperationType = operationType;
            
            }
            [Newtonsoft.Json.JsonProperty("operation")]
            [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
            [JsonPropertyName("operation")]
            [JsonConverter(typeof(JsonStringEnumConverter))]
            public OperationType OperationType { get; set; }
            public override string ToString()
                => OperationType.ToString() + (Optional ? "?" : "");
        }
    }


}
