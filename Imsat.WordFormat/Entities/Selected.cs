using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Imsat.Formats
{
    public class Selected : ISelected
    {
        private readonly IEnumerable<ISelectedElement> _selectedElements = new List<ISelectedElement>();

        public Selected(IEnumerable<ISelectedElement> selectedElements)
        {
            _selectedElements = selectedElements;
        }

        public IEnumerator<ISelectedElement> GetEnumerator() => _selectedElements.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    }
}
