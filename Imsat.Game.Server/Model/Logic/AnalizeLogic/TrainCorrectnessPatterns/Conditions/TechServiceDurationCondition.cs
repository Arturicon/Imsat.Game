using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Settings;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns.Conditions
{
    class TechServiceDurationCondition : ICorrectnessCondition
    {
        private readonly InitialData _elementsSettings;

        public TechServiceDurationCondition(InitialData elementsSettings)
        {
            this._elementsSettings = elementsSettings;
        }

        public bool CheckCorrectness(IEnumerable<IOperation> operations)
        {
            var techServices = operations.Where(x => x is TechServiceOperation);
            if (techServices.Count() != 2)
                return false;

            var duration = _elementsSettings.GetOperationSetting(OperationType.TechService).Value;
            var needDuration = ((double)duration / 2) % 2 == 0 ? duration / 2 : duration / 2 + 1;
            foreach (var service in techServices)
            {
                if (((TimeSpan)service.Duration).TotalMinutes != needDuration)
                    return false;
            }
            return true;
        }
    }
}
