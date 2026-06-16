using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Imsat.Formats
{
    public interface ITable : ISelectedElement
    {
        int RowCount { get; }
        int ColumnCount { get; }
        IEnumerable<ICell> Cells { get; }
    }
}
