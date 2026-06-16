using Imsat.Game.Model.Entities.Trains;

namespace Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns
{
    public interface ITrainCorrectnessChecker
    {
        bool CheckTrainCorrectness(ITrain train);
    }
}
