using Imsat.Game.Model.Entities.Operations;
using System.Collections.Generic;

namespace Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns.Conditions
{
    class GroupORConditions : ICorrectnessCondition
    {
        private readonly IEnumerable<ICorrectnessCondition> _correctnessConditions;

        public GroupORConditions(params ICorrectnessCondition[] correctnessConditions)
        {
            _correctnessConditions = correctnessConditions;
        }

        public bool CheckCorrectness(IEnumerable<IOperation> operations)
        {
            foreach (var conditions in _correctnessConditions)
            {
                if (conditions.CheckCorrectness(operations))
                    return true;
            }
            return false;
        }
    }
}
