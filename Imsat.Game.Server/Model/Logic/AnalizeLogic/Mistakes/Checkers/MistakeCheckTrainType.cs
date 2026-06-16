using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Extensions;
using System.Linq;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Settings;
using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    class MistakeCheckTrainType : IMistakeChecker
    {
        private readonly InitialData _elementsSettings;
        private readonly TrainCatalog _trainCatalog;

        public MistakeGroup MistakeGroup => MistakeGroup.Conceptual;
        public MistakeType MistakeType => MistakeType.WrongType;
        public string MistakeMessage => MistakeType.GetDescription();

        public MistakeCheckTrainType(InitialData elementsSettings, TrainCatalog trainCatalog)
        {
            this._elementsSettings = elementsSettings;
            this._trainCatalog = trainCatalog;
        }
        public void CheckMistakes()
        {
            foreach (var train in _trainCatalog.Trains)
            { 
                var trainMark = _elementsSettings.ArrivalMarks.FirstOrDefault(x => x.Title == train.Number);
                if (trainMark != null && trainMark.TrainType != train.TrainType)
                {
                    train.AddMistake(new Mistake(MistakeMessage, "", MistakeType, train.GetIds(), MistakeGroup));
                }
            }
        }
    }
}
