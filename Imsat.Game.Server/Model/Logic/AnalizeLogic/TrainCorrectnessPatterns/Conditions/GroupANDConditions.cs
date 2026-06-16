using Imsat.Game.Model.Entities.Operations;
using System.Collections.Generic;

namespace Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns.Conditions
{
    class GroupANDConditions : ICorrectnessCondition
    {
        private readonly IEnumerable<ICorrectnessCondition> _correctnessConditions;

        public GroupANDConditions(params ICorrectnessCondition[] correctnessConditions)
        {
            _correctnessConditions = correctnessConditions;
        }

        public bool CheckCorrectness(IEnumerable<IOperation> operations)
        {
            foreach (var conditions in _correctnessConditions)
            {
                if (!conditions.CheckCorrectness(operations))
                    return false;
            }
            return true;
        }
    }
}
