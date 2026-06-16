using Newtonsoft.Json.Converters;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Imsat.Game.DTO.OrderRules
{
    public class OrderRuleCondition
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public OrderRuleModel Model { get; set; }
        [Newtonsoft.Json.JsonProperty("traintype")]
        [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
        [JsonPropertyName("traintype")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public TrainType TrainType { get; set; }
        [Newtonsoft.Json.JsonProperty("stationtype")]
        [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
        [JsonPropertyName("stationtype")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public StationType StationType { get; set; }
        public bool IsUseTechServiceDuration { get; set; }
        [DefaultValue(true)]
        [Newtonsoft.Json.JsonProperty(nameof(IsActive), DefaultValueHandling = Newtonsoft.Json.DefaultValueHandling.Ignore)]
        public bool IsActive { get; set; } = true;
        public OrderRuleCondition Clone()
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<OrderRuleCondition>(Newtonsoft.Json.JsonConvert.SerializeObject(this));
        }
    }


}
