using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Imsat.Formats
{
    public interface ICell
    {
        int Column { get; set; }
        int Row { get; set; }
        double Width { get; set; }
        double Height { get; set; }
        string Text { get; set; }
        int RowSpan { get; set; }
        int ColumnSpan { get; set; }
    }
}
