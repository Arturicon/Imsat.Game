using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Trains;
using Imsat.Game.Model.Extensions;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    class MistakeCheckerMissingLocoService : IMistakeChecker //only for p1
    {
        private readonly TrainCatalog _trainCatalog;
        public MistakeGroup MistakeGroup => MistakeGroup.Structural;
        public MistakeType MistakeType => MistakeType.MissingLocoService;
        public string MistakeMessage => MistakeType.GetDescription();

        public MistakeCheckerMissingLocoService(TrainCatalog trainCatalog)
        {
            this._trainCatalog = trainCatalog;
        }
        
        public void CheckMistakes()
        {
            foreach(var train in _trainCatalog.Trains.Select(x=>x as P1Train))
            {
                if (train.TrainType == TrainType.P1LocoServeTrain && train.LocomotiveTechService == null)
                    train.AddMistake(new Mistake(MistakeMessage, "", MistakeType, train.GetIds(), MistakeGroup));
            }
        }
    }
}
