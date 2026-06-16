using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns.Conditions;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Entities.Trains;


namespace Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns.Checkers
{
    internal class TrainCorrectnesCheckerFirstPhase : TrainCorrectnesChecker
    {
        //protected readonly ICorrectnessCondition _blackP1TrainGroupConditions;
        //protected readonly ICorrectnessCondition _blueP1TrainGroupConditions;
        public TrainCorrectnesCheckerFirstPhase(TrainPatternsCatalog trainPatternsCatalog) : base(trainPatternsCatalog)
        {
            //_trainPatternsCatalog.Get(TrainType.UsualTrain, 1, StationType.One);
            //_blackP1TrainGroupConditions = Generate(TrainType.UsualTrain, StationType.One);// new PatternCondition(_trainPatternsCatalog.PatternPhase1Black1);
            //_blueP1TrainGroupConditions = Generate(TrainType.P1LocoServeTrain, StationType.One);// new PatternCondition(_trainPatternsCatalog.PatternPhase1Blue1);
        }

        public override bool CheckTrainCorrectness(ITrain train)
        {
            switch (train.TrainType)
            {
                case TrainType.UsualTrain:
                    return Generate(TrainType.UsualTrain, StationType.One).CheckCorrectness(train);
                case TrainType.P1LocoServeTrain:
                    return Generate(TrainType.P1LocoServeTrain, StationType.One).CheckCorrectness(train);
                default: return false;
            }
        }
    }
}
