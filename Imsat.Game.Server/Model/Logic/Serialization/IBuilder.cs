using System.Collections.Generic;

namespace Imsat.Game.Model.Serialization
{
    interface IBuilder<T>
    {
        void Build(IEnumerable<T> dto);
    }
}
