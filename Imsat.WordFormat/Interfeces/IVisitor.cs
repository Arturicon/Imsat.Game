using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Imsat.Formats.WordFormat;

namespace Imsat.Formats
{
    public interface IVisitor
    {
        void ExportTable(ITable table);
        void ExportText(IText text, TextConfig textConfig);
    }
}
