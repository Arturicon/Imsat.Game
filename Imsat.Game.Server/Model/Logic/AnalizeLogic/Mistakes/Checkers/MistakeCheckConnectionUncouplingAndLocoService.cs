using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Entities.Trains;
using Imsat.Game.Model.Extensions;
using Imsat.Game.Model.Logic;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    class MistakeCheckConnectionUncouplingAndLocoService : IMistakeChecker //only for p1 
    {
        private readonly TrainCatalog _trainCatalog;

        public MistakeType MistakeType => MistakeType.LocoAndUncoupling;
        public string MistakeMessage => MistakeType.GetDescription();
        public MistakeGroup MistakeGroup => MistakeGroup.Conceptual;

        public MistakeCheckConnectionUncouplingAndLocoService(TrainCatalog trainCatalog)
        {
            _trainCatalog = trainCatalog;
        }

        public void CheckMistakes()
        {
            foreach (var train in _trainCatalog.Trains)
            {
                if (!(train is P1Train))
                    continue;

                var p1Train = train as P1Train;

                if (p1Train.TrainType != TrainType.P1LocoServeTrain)
                    continue;

                if (p1Train.LocomotiveTechService == null)
                {
                    p1Train.AddMistake(new Mistake(MistakeMessage, $"", MistakeType, p1Train.GetIds(), MistakeGroup));
                    continue;
                }

                bool isMistake = false;
                var ids = new List<string>
                {
                    p1Train.LocomotiveTechService.Id
                };
                var isUncoupling = TryGetUncoupling(p1Train, out IOperation uncoupling);
                if (isUncoupling)
                {
                    if (uncoupling.EndTime != p1Train.LocomotiveTechService.StartTime)
                    {
                        ids.Add(uncoupling.Id);
                        isMistake = true;
                    }
                }
                var isHitching = TryGetHitching(p1Train, out IOperation hitching);
                if (isHitching)
                {
                    if (hitching.StartTime != p1Train.LocomotiveTechService.EndTime)
                    {
                        ids.Add(hitching.Id);
                        isMistake = true;
                    }
                }

                if (!isUncoupling && !isHitching)
                {
                    ids.AddRange(p1Train.GetIds());
                    isMistake = true;
                }

                if (isMistake)
                {
                    p1Train.AddMistake(new Mistake(MistakeMessage, $"", MistakeType, ids, MistakeGroup));
                }
            }
        }

        private bool TryGetHitching(P1Train train, out IOperation hitching)
        {
            var operations = train.GetOperations<IOperation>();
            var uncops = operations.Where(x => x is UncouplingOperation);
            if (!uncops.Any())
            {
                hitching = null;
                return false;
            }
            else if (uncops.Count() == 1)
            {
                var index = operations.ToList().IndexOf(uncops.First());
                if (Math.Abs(operations.Count() - index) > index)
                {
                    hitching = null;
                    return false;
                }
                else
                {
                    hitching = uncops.First();
                    return true;
                }
            }
            else
            {
                hitching = uncops.Last();
                return true;
            }
        }

        private bool TryGetUncoupling(P1Train train, out IOperation uncoupling)
        {
            var operations = train.GetOperations<IOperation>();
            var uncops = operations.Where(x => x is UncouplingOperation);
            if (!uncops.Any())
            {
                uncoupling = null;
                return false;
            }
            else if (uncops.Count() == 1)
            {
                var index = operations.ToList().IndexOf(uncops.First());
                if (Math.Abs(operations.Count() - index) > index)
                {
                    uncoupling = uncops.First();
                    return true;
                }
                else
                {
                    uncoupling = null;
                    return false;
                }
            }
            else
            {
                uncoupling = uncops.First();
                return true;
            }
        }
    }
}

