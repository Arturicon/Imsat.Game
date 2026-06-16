using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Entities.Trains;
using Imsat.Game.Model.Extensions;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    class MistakeCheckerChangeCrewControl : IMistakeChecker //only for p1
    {
        private readonly TrainCatalog _trainCatalog;
        public MistakeType MistakeType => MistakeType.ChangeCrewControl;
        public string MistakeMessage => MistakeType.GetDescription();
        public MistakeGroup MistakeGroup => MistakeGroup.Conceptual;
        public MistakeCheckerChangeCrewControl(TrainCatalog trainCatalog)
        {
            this._trainCatalog = trainCatalog;
        }

        public void CheckMistakes()
        {
            foreach (var train in _trainCatalog.Trains.Select(x => x as P1Train))
            {
                if (train.TryGetOperation(out ReduceBrakeOperation reduce) && train.ChangingCrew != null)
                {
                    if (reduce.StartTime < train.ChangingCrew.StartTime)
                        train.AddMistake(new Mistake(MistakeMessage, "", MistakeType, new string[] { reduce.Id, train.ChangingCrew.Id }, MistakeGroup));
                }
            }
        }
    }
}
