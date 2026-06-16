using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Entities.Trains;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    abstract class BaseMistakeCheckParallel : IMistakeChecker
    {
        public abstract MistakeType MistakeType { get; }
        public abstract string MistakeMessage { get; }
        public MistakeGroup MistakeGroup => MistakeGroup.Conceptual;

        public abstract void CheckMistakes();

        protected void CheckCrossing(IEnumerable<OperationShell> operationsShells, int maxParallel)
        {
            foreach (var operShell in operationsShells)
            {
                var parallelGroups = GetCrossings(operShell, operationsShells);
                foreach (var parallelOperations in parallelGroups)
                {
                    if (parallelOperations.Count() < maxParallel + 1)
                        continue;

                    var ordered = parallelOperations.OrderBy(x => x.Train.StartTime).ThenBy(x => x.Train.RailwayTrack);

                    if (ordered.ToList().GetRange(0, maxParallel).Contains(operShell)) //if this train in maxParallel range it is correct, other - wrong
                        continue;

                    var ids = parallelOperations.Select(x => x.Operation.Id);
                    var operName = ordered.First().Operation.Name;
                    operShell.Train.AddMistake(new Mistake($"{MistakeMessage} ({operName})", $"Поезд №{operShell.Train.Number}", MistakeType, ids, MistakeGroup));
                }
            }
        }

        private IEnumerable<List<OperationShell>> GetCrossings(OperationShell shell, IEnumerable<OperationShell> operations)
        {
            var allParallelOperations = operations.Where(x => x.Train.Number != shell.Train.Number).Where(x => shell.Operation.CheckCrossTime(x.Operation));
            var crossingGroups = new List<List<OperationShell>>
            {
                new List<OperationShell> { shell }
            };
            bool isAddNewGroup = false;
            foreach (var oper in allParallelOperations)
            {
                foreach (var groups in crossingGroups)
                {
                    if (groups.All(x => x.Operation.CheckCrossTime(oper.Operation)))
                    {
                        groups.Add(oper);
                        continue;
                    }
                    isAddNewGroup = true;
                }
                if (isAddNewGroup)
                {
                    var newOne = new List<OperationShell> { shell, oper };
                    crossingGroups.Add(newOne);
                    var past = crossingGroups.SelectMany(x => x).Distinct().Except(newOne);
                    foreach (var op in past)
                        if (newOne.All(x => x.Operation.CheckCrossTime(op.Operation)))
                            newOne.Add(op);
                    isAddNewGroup = false;
                }

            }
            return crossingGroups;
        }

        internal struct OperationShell
        {
            public IOperation Operation;
            public ITrain Train;

            public override bool Equals(object obj)
            {
                if (obj == null) return false;
                if (obj is OperationShell shell)
                {
                    return Train.Number == shell.Train.Number;
                }
                return false;
            }

            public override int GetHashCode()
            {
                return Train.Number.GetHashCode();
            }
        }
    }
}
