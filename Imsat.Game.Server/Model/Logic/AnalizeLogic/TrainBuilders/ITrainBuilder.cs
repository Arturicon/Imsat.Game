using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;

namespace Imsat.Game.Model.AnalizeLogic.TrainBuilders
{
    public interface ITrainBuilder
    {
        TrainCatalog GetTrainReport(OperationCatalog catalog, InitialData initialData, TrainPatternsCatalog trainPatternsCatalog);
    }
}
