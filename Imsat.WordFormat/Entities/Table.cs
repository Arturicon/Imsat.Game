using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Imsat.Formats
{
    public class Table : ITable
    {
        public int RowCount { get; set; }

        public int ColumnCount { get; set; }

        public IEnumerable<ICell> Cells { get; set; }

        public void ExportElement(IVisitor visitor)
        {
            visitor.ExportTable(this);
        }
    }
}
