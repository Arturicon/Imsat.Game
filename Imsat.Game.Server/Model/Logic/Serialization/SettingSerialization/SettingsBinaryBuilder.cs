using Imsat.Game.DTO;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Security.Principal;

namespace Imsat.Game.Model.Serialization.SettingSerialization
{
    class SettingsBinaryBuilder : IBuilder<MemberInitDataDto>
    {
        public MemoryStream Stream { get; set; }
        private readonly BinarySerializer _serializer;
        public SettingsBinaryBuilder()
        {
            _serializer = new BinarySerializer();
        }
        public void Build(IEnumerable<MemberInitDataDto> dto)
        {
            Stream = _serializer.SerializeToMemory(dto);
            Stream.Position = 0;
        }
    }
}
