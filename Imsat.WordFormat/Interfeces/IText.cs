using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Imsat.Formats
{
    public interface IText : ISelectedElement
    {
        string Value { get; }
    }
}
