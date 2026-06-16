using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Model.AnalizeLogic.CheckMistakes;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Extensions;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.Mistakes
{
    class MistakeCheckDefault : IMistakeChecker
    {
        private readonly TrainCatalog _trainCatalog;
        public string MistakeMessage => MistakeType.GetDescription(); //"Нарушен порядок операций";
        public MistakeType MistakeType => MistakeType.Undefined;
        public MistakeGroup MistakeGroup => MistakeGroup.Structural;


        public MistakeCheckDefault(TrainCatalog trainCatalog)
        {
            _trainCatalog = trainCatalog;
        }

        public void CheckMistakes()
        {
            foreach (var train in _trainCatalog.Trains)
            {
                if (!train.IsStructureCorrectness && !train.Mistakes.Any(x => x.MistakeGroup == MistakeGroup.Structural))
                {
                    train.AddMistake(new Mistake(MistakeMessage, $"", MistakeType, train.GetIds(), MistakeGroup));
                }
            }
        }
    }
}
