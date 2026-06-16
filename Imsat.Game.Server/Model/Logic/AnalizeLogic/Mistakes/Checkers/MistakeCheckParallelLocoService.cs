using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Trains;
using Imsat.Game.Model.Extensions;
using System.Linq;
using System.Xml.Schema;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    class MistakeCheckParallelLocoService : BaseMistakeCheckParallel //only for p1
    {
        private readonly TrainCatalog _trainCatalog;

        public override MistakeType MistakeType => MistakeType.LocoOnPTOL;
        public override string MistakeMessage => MistakeType.GetDescription();

        public MistakeCheckParallelLocoService(TrainCatalog trainCatalog)
        {
            this._trainCatalog = trainCatalog;
        }
        public override void CheckMistakes()
        {
            var trainShells = _trainCatalog.Trains
                    .Select(x => x as P1Train)
                    .Where(x => x.LocomotiveTechService != null)
                    .Select(x => new OperationShell { Train = x, Operation = x.LocomotiveTechService });

            var maxParallel = 2;
            CheckCrossing(trainShells, maxParallel);
        }
    }
}
