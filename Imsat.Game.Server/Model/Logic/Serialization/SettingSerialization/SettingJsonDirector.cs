using Imsat.Game.DTO;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Imsat.Game.Model.Serialization
{
    class SettingJsonDirector
    {
        private IEnumerable<MemberInitDataDto> _dto;
        public SettingJsonDirector(string data)
        {
            _dto = JsonConvert.DeserializeObject<IEnumerable<MemberInitDataDto>>(data);
        }
        public void Build(IBuilder<MemberInitDataDto> builder)
        {
            builder.Build(_dto);
        }
    }
}
