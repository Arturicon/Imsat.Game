using Imsat.Game.Model.Entities.Operations;
using System.Collections.Generic;

namespace Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns
{
    interface ICorrectnessCondition
    {
        bool CheckCorrectness(IEnumerable<IOperation> operations);
    }
}
