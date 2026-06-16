using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Extensions;
using Imsat.Game.Model.Logic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    class MistakeCheckerMissingTrainP1 : IMistakeChecker
    {
        private readonly TrainCatalog _trainCatalog;
        private readonly OperationCatalog _operationCatalog;

        public MistakeGroup MistakeGroup => MistakeGroup.Conceptual;
        public MistakeType MistakeType => MistakeType.MissingTrain;
        public string MistakeMessage => MistakeType.GetDescription();
        public MistakeCheckerMissingTrainP1(TrainCatalog trainCatalog, OperationCatalog operationCatalog)
        {
            this._trainCatalog = trainCatalog;
            this._operationCatalog = operationCatalog;
        }

        public void CheckMistakes()
        {
            //var missingTrainMarks = _elementsSettings.ArrivalMarks.Where(mark => !_trainCatalog.Trains.Any(train => train.Number == mark.Title));
            var arrivalMarks = _operationCatalog.GetOperations<TrainMarkOperation>().Where(x => x.IsArrival && x.Active);
            var missingTrainMarks = arrivalMarks.Where(mark => !_trainCatalog.Trains.Any(train => train.Number == mark.TrainNumber));
            foreach (var missingTrainMark in missingTrainMarks)
            {
                foreach (var train in _trainCatalog.Trains)
                {
                    if (train.StartTime > missingTrainMark.EndTime)
                    {
                        train.AddMistake(new Mistake($"{MistakeMessage}{missingTrainMark.TrainNumber}", $"", MistakeType, new string[] { missingTrainMark.Id }, MistakeGroup));
                    }
                }
            }
        }
    }
}
