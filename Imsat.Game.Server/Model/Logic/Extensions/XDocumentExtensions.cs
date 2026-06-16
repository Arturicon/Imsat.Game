using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml.Linq;

namespace Imsat.Game.Model.Extensions
{
    public static class XDocumentExtensions
    {
        public static byte[] ToByteArray(this XDocument xDoc)
        {
            byte[] buffer;
            using (MemoryStream memoryStream = new MemoryStream())
            {
                xDoc.Save(memoryStream);
                buffer = memoryStream.ToArray();
            }
            return buffer;
        }
    }
}
