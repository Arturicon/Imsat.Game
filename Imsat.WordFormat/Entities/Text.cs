using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Imsat.Formats
{
    public class Text : IText
    {
        public string Value { get; set; }
        public TextConfig TextConfig { get; set; } 

        public void ExportElement(IVisitor visitor)
        {
            visitor.ExportText(this, TextConfig);
        }
    }
}
