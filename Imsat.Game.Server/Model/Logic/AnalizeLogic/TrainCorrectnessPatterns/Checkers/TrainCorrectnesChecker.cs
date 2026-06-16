using Imsat.Game.DTO;
using Imsat.Game.DTO.OrderRules;
using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns.Conditions;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Entities.Trains;
using Imsat.Game.Model.Settings;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns.Checkers
{
    abstract class TrainCorrectnesChecker : ITrainCorrectnessChecker
    {
        protected TrainPatternsCatalog _trainPatternsCatalog;
        
        public TrainCorrectnesChecker(TrainPatternsCatalog trainPatternsCatalog)
        {
            _trainPatternsCatalog = trainPatternsCatalog;
        }
        
        public abstract bool CheckTrainCorrectness(ITrain train);
        protected ICorrectnessCondition Generate(TrainType trainType, StationType stationType, InitialData settings = null)
        {
            var cond = _trainPatternsCatalog.Get(trainType, stationType)
            .Select<OrderRuleCondition, ICorrectnessCondition>(x =>
            {
                if (x.IsUseTechServiceDuration)
                {
                    return new GroupANDConditions(new PatternCondition(x.Model, _trainPatternsCatalog.BlockContext), new TechServiceDurationCondition(settings ?? throw new ArgumentNullException(nameof(settings))));
                }
                else
                {
                    return new PatternCondition(x.Model, _trainPatternsCatalog.BlockContext);
                }
            }).ToArray();
            switch (cond.Length)
            {
                case 0: return new FalseCorrectnessCondition();
                case 1: return cond[0];
                default: return new GroupORConditions(cond);
            }

        }
        private class FalseCorrectnessCondition : ICorrectnessCondition
        {
            public bool CheckCorrectness(IEnumerable<IOperation> operations) => false;
        }

    }
}
