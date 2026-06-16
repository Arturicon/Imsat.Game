using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns.Conditions;
using Imsat.Game.Model.Entities.Trains;
using Imsat.Game.Model.Settings;


namespace Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns.Checkers
{
    internal class TrainCorrectnesCheckerSecondPhase : TrainCorrectnesChecker
    {
        protected readonly ICorrectnessCondition _blackP2TrainGroupConditions;
        protected readonly ICorrectnessCondition _shuntingP2TrainGroupConditions;
        private readonly InitialData _settings;

        public TrainCorrectnesCheckerSecondPhase(InitialData settings, TrainPatternsCatalog trainPatternsCatalog) : base(trainPatternsCatalog)
        {
            _blackP2TrainGroupConditions = Generate(TrainType.UsualTrain, settings.StationType, settings);
            _shuntingP2TrainGroupConditions = Generate(TrainType.P2ShuntingTrain, settings.StationType, settings);
            _settings = settings;

            //_blackP2TrainGroupConditions = new GroupORConditions(new PatternCondition(_trainPatternsCatalog.PatternPhase2Black1),
            //   new PatternCondition(_trainPatternsCatalog.PatternPhase2Black2), new PatternCondition(_trainPatternsCatalog.PatternPhase2Black3));

            //_shuntingP2TrainGroupConditions = new GroupORConditions(
            //    new PatternCondition(_trainPatternsCatalog.PatternPhase2Shunting1),
            //    new PatternCondition(_trainPatternsCatalog.PatternPhase2Shunting2),
            //    new PatternCondition(_trainPatternsCatalog.PatternPhase2Shunting3),
            //    new PatternCondition(_trainPatternsCatalog.PatternPhase2Shunting4),
            //    new GroupANDConditions(new PatternCondition(_trainPatternsCatalog.PatternPhase2Shunting5), new TechServiceDurationCondition(settings)),
            //    new GroupANDConditions(new PatternCondition(_trainPatternsCatalog.PatternPhase2Shunting6), new TechServiceDurationCondition(settings))
            //    );
        }

        public override bool CheckTrainCorrectness(ITrain train)
        {
            switch (train.TrainType)
            {
                case TrainType.UsualTrain:
                    return Generate(TrainType.UsualTrain, _settings.StationType, _settings).CheckCorrectness(train);
                case TrainType.P2ShuntingTrain:
                    return Generate(TrainType.P2ShuntingTrain, _settings.StationType, _settings).CheckCorrectness(train);
                default: return false;
            }

        }
    }
}
