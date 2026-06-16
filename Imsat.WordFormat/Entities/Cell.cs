using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Imsat.Formats
{
    public class Cell : ICell
    {
        public int Column { get; set; }
        public int Row { get; set; }
        public double Width { get; set; } //%
        public double Height { get; set; }
        public string Text { get; set; }
        public int RowSpan { get; set; } = 1;
        public int ColumnSpan { get; set; } = 1;
    }
}
