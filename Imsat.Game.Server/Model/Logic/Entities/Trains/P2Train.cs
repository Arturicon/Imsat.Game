using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Operations;
using System;

namespace Imsat.Game.Model.Entities.Trains
{
    public class P2Train : BaseTrain
    {
        public override TrainType TrainType => DefineTrainType();
        public override bool IsStructureCorrectness => _isPatternMatching;

        protected override string DefineTrainNumber()
        {
            if (TryGetOperation(out ArrivalOperation arrival))
            {
                return arrival.TrainNumber;
            }
            else if (TryGetOperation(out DepartureOperation departure))
            {
                return departure.TrainNumber;
            }
            else
                return "0";
        }

        private TrainType DefineTrainType()
        {
            if (TryGetOperation(out ArrivalOperation arrival))
            {
                return arrival.TrainType;
            }
            else 
            {
                return this.Contains<ShuntingWorkOperation>() ? TrainType.P2ShuntingTrain : TrainType.UsualTrain;
            }
            //return TrainType.Unknown;

            //return this.Contains<ShuntingWorkOperation>() ? TrainType.P2ShuntingTrain : TrainType.UsualTrain;
        }
    }
}
