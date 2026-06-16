using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Entities.Trains;

namespace Imsat.Game.Model.Extensions
{
    public static class OperationExtensions
    {
        public static int GetSequenceNumber(this IOperation operation, ITrain train)
        {
            int number = 0;
            foreach(var oper in train)
            {
                if(oper == operation)
                    return number;
                number++;
            }
            return -1;
        }
    }
}
