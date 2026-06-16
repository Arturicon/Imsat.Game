using Imsat.Game.DTO;
using System.Collections.Generic;
using System.IO;

namespace Imsat.Game.Model.Serialization
{
    class SettingsBinaryDirector
    {
        private readonly BinarySerializer _serializer;
        private readonly MemoryStream _memoryStream;

        public SettingsBinaryDirector(MemoryStream memoryStream)
        {
            _serializer = new BinarySerializer();
            _memoryStream = memoryStream;
        }

        public void Build(IBuilder<MemberInitDataDto> builder)
        {
            var data = _serializer.DeserializeFromMemory(_memoryStream);
            builder.Build((IEnumerable<MemberInitDataDto>)data);
        }
    }
}
