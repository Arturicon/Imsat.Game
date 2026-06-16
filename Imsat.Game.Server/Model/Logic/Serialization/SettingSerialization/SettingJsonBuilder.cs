using Imsat.Game.DTO;
using Newtonsoft.Json;
using System.Collections.Generic;


namespace Imsat.Game.Model.Serialization.SettingSerialization
{
    class SettingJsonBuilder : IBuilder<MemberInitDataDto>
    {
        public string Data { get; set; }
        public void Build(IEnumerable<MemberInitDataDto> dto)
        {
            Data = JsonConvert.SerializeObject(dto, Formatting.Indented);
        }
    }
}
