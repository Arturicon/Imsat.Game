using System;
using System.Collections.Generic;
using System.Text;

namespace Imsat.Game.Model.Utilities
{
    public interface IClone<T>
    {
        T Clone();
    }
}
