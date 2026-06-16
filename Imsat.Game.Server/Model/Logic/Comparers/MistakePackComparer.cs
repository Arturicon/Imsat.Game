using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Video;
using System.Collections.Generic;

namespace Imsat.Game.Model.Comparers
{
    class MistakePackComparer : IEqualityComparer<MistakePack>
    {
        bool IEqualityComparer<MistakePack>.Equals(MistakePack x, MistakePack y)
        {
            if (x.Mistake == y.Mistake)
                return true;
            else
                return false;
        }

        int IEqualityComparer<MistakePack>.GetHashCode(MistakePack obj)
        {
            return obj.Mistake.GetHashCode();
        }
    }
}
