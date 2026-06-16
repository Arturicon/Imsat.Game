using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Imsat.Game.DTO.OrderRules
{

    [JsonConverter(typeof(Converter))]
    public class OrderRuleBlockContext
    {
        [Newtonsoft.Json.JsonProperty("data")]
        public Dictionary<string, OrderRuleModel> _blockRefs { get; private set; } = new Dictionary<string, OrderRuleModel>();        
        public OrderRuleBlockContext RegisterBlock(string name, Func<IOrderRuleBuilder, IOrderRuleBuilder> definition)  
        {
            var b = new OrderRuleJsonFormat.Builder();
            definition(b).End();
            return RegisterBlock(name, b.Result);
        }
        public OrderRuleBlockContext RegisterBlock(string name, OrderRuleModel definition)
        {            
            _blockRefs[name] = definition;
            return this;
        }
        public IOrderRuleBuilder Invoke(IOrderRuleBuilder builder, string name)
        {
            new OrderRuleJsonFormat.Director(_blockRefs[name], builder, false).Compute();
            return builder;
        }
        [JsonIgnore]
        [Newtonsoft.Json.JsonIgnore]
        public ICollection<string> Names=>_blockRefs.Keys;

        public sealed class Converter : JsonConverter<OrderRuleBlockContext>
        {            
            internal class Dto
            {
                public Dictionary<string,OrderRuleModel> data { get; set; }
            }
            public override OrderRuleBlockContext Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                var dto = JsonSerializer.Deserialize<Dto>(ref reader, options);
                return new OrderRuleBlockContext() { _blockRefs = dto.data };
            }

            public override void Write(Utf8JsonWriter writer, OrderRuleBlockContext value,
                JsonSerializerOptions options)
            {
                JsonSerializer.Serialize(writer, new Dto { data = value._blockRefs }, options);
            }
        }
        public OrderRuleBlockContext Clone()
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<OrderRuleBlockContext>(Newtonsoft.Json.JsonConvert.SerializeObject(this));
        }
    }
    


}
