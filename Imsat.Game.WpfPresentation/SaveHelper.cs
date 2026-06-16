using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Imsat.Game.WpfPresentation
{
    class SaveHelper
    {
        public async Task SaveAsync(string data, string path)
        {
            using (var writer = new StreamWriter(path, false))
            {
                await writer.WriteAsync(data);
            }
        }
        public string Load(string path)
        {
            string str = "";
            using (var stream = new StreamReader(path))
            {
                string line;
                while ((line = stream.ReadLine()) != null)
                {
                    str += line;
                }
            }
            return str;
        }

    
    }
}
