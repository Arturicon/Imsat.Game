using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Operations;
using System.Collections.Generic;

namespace Imsat.Game.Model.Entities.Trains
{
    public class P1Train : BaseTrain
    {
        public override TrainType TrainType => DefineTrainType();
        public override bool IsStructureCorrectness => ExtraOperationsCorrectness() && _isPatternMatching;
        public IOperation LocomotiveCrew { get; set; }
        public IOperation LocomotiveTechService { get; set; }
        public IOperation ChangingCrew { get; set; }
     
        private bool ExtraOperationsCorrectness()
        {
            var con1 = TrainType == TrainType.P1LocoServeTrain ? LocomotiveTechService != null : true;
            return LocomotiveCrew != null && ChangingCrew != null && con1;
        }

        private TrainType DefineTrainType()
        {
            return TryGetOperation(out ArrivalOperation arrival) ? arrival.TrainType : TrainType.Unknown;
        }

        public override IEnumerable<string> GetIds()
        {
            var ids = base.GetIds();
            var allIds = new List<string>();
            if (LocomotiveCrew != null)
                allIds.Add(LocomotiveCrew.Id);
            if (ChangingCrew != null)
                allIds.Add(ChangingCrew.Id);

            allIds.AddRange(ids);
            return allIds;
        }
    }
}
