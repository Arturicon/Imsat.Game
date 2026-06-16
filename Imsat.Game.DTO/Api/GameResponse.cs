using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json.Serialization;

namespace Imsat.Game.DTO.Api
{
    
    public class GameResponse
    {
        public int Id { get; set; }
        public IEnumerable<(int pageId, string error)> FailedPages { get; set; }
        public IEnumerable<MemberInfoDto> Members { get; set; }


    }
    public class MemberInfoDto
    {
        public string Name { get; set; }
        public int Id { get; set; }
        public byte[] Data { get; set; }
    }

    public class FileResult
    {
        public Stream Stream { get; set; }
        public long Length { get; set; }
        public string Name { get; set; }
        public string Extension => Path.GetExtension(Name);

        public static implicit operator bool(FileResult result)
        {
            return result.Stream != null;
        }
    }
}
