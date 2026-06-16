using Imsat.Game.Model.AnalizeLogic.CheckMistakes;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Video;
using Imsat.Game.Model.Entities.Operations;
using System.Collections.Generic;

namespace Imsat.Game.Model.Comparers
{
    class LocoCrewComparer : IEqualityComparer<LocoCrewArrivalOperation>
    {
        bool IEqualityComparer<LocoCrewArrivalOperation>.Equals(LocoCrewArrivalOperation x, LocoCrewArrivalOperation y)
        {
            if (x == null && y == null)
                return true;
            else if (x == null || y == null)
                return false;
            else if (x.ScheduleTime == y.ScheduleTime)
                return true;
            else
                return false;
        }

        int IEqualityComparer<LocoCrewArrivalOperation>.GetHashCode(LocoCrewArrivalOperation obj)
        {
            return obj.ScheduleTime.GetHashCode();
        }
    }
}
