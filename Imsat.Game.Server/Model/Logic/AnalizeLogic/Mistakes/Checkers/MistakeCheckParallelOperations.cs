using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    class MistakeCheckParallelOperations : BaseMistakeCheckParallel
    {
        public override MistakeType MistakeType => MistakeType.ParallelOperation;
        public override string MistakeMessage => MistakeType.GetDescription();

        private readonly List<Type> _observedOperations = new List<Type>
        {
            typeof(FixationOperation), typeof(DepartureOperation), typeof(ArrivalOperation), typeof(ReduceBrakeOperation), typeof(TechServiceOperation)
        };
        private readonly TrainCatalog _trainCatalog;

        public MistakeCheckParallelOperations(TrainCatalog trainCatalog)
        {
            this._trainCatalog = trainCatalog;
        }
        public override void CheckMistakes()
        {
            foreach (var observedType in _observedOperations)
            {
                //var trains = _trainCatalog.Trains
                //    .Where(x => x.TryGetOperations(observedType, out IEnumerable<IOperation> operations));
                //    .Select(x => new OperationShell { Train = x, Operation = x.GetOperations(observedType) });

                var operationShells = new List<OperationShell>();
                foreach(var train in _trainCatalog.Trains)
                {
                    if (!train.TryGetOperations(observedType, out IEnumerable<IOperation> operations))
                        continue;
                    foreach (var operation in operations)
                    {
                        operationShells.Add(new OperationShell { Train = train, Operation = operation });
                    }
                }

                var maxParallel = 1;
                CheckCrossing(operationShells, maxParallel);
            }
        }        
    }    
}
