using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Imsat.Game.WpfPresentation.Utilities
{
    public class FileResult
    {
        public Stream Stream { get; set; }
        public long Length { get; set; }
        public string Name { get; set; }
        public string Extension => Path.GetExtension(Name);

        public static implicit operator bool(FileResult result) => result.Stream != null;
    }
}
