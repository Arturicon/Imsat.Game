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
    class MistakeCheckerMissingTrainP2 : IMistakeChecker
    {
        private readonly TrainCatalog _trainCatalog;
        private readonly OperationCatalog _operationCatalog;

        public MistakeGroup MistakeGroup => MistakeGroup.Conceptual;
        public MistakeType MistakeType => MistakeType.MissingTrain;
        public string MistakeMessage => MistakeType.GetDescription();

        public MistakeCheckerMissingTrainP2(TrainCatalog trainCatalog, OperationCatalog operationCatalog)
        {
            this._trainCatalog = trainCatalog;
            this._operationCatalog = operationCatalog;
        }
        public void CheckMistakes()
        {
            var arrivalMarks = _operationCatalog.GetOperations<TrainMarkOperation>().Where(x => x.IsArrival && x.Active);
            var missingTrainMarks = arrivalMarks.Where(mark => !_trainCatalog.Trains.Any(train => train.Number == mark.TrainNumber));

            var transitTrains = _trainCatalog.Trains.Where(x => x.TrainType == TrainType.UsualTrain);
            foreach (var missingTrainMark in missingTrainMarks)
            {
                foreach (var train in transitTrains)
                {
                    if (train.StartTime > missingTrainMark.EndTime)
                    {
                        train.AddMistake(new Mistake($"{MistakeMessage}{missingTrainMark.TrainNumber}", $"", MistakeType, new string[] { missingTrainMark.Id }, MistakeGroup));
                    }
                }
            }


            var shuntingTrains = _trainCatalog.Trains.Where(x => x.TrainType == TrainType.P2ShuntingTrain);
            foreach (var train in shuntingTrains)
            {
                if (train.Contains<ArrivalOperation>())
                {
                    foreach (var missingTrainMark in missingTrainMarks)
                    {
                        if (train.StartTime > missingTrainMark.EndTime)
                        {
                            train.AddMistake(new Mistake($"{MistakeMessage}{missingTrainMark.TrainNumber}", $"", MistakeType, new string[] { missingTrainMark.Id }, MistakeGroup));
                        }
                    }
                }
                else
                {
                    var connectingTrains = _trainCatalog.ShuntingLinks
                        .Where(x => x.Item2 == train.Number)
                        .Select(x => _trainCatalog.Trains.FirstOrDefault(y => y.Number == x.Item1))
                        .Where(x => x != null)
                        .Distinct();

                    if (connectingTrains == null)
                        continue;

                    foreach (var missingTrainMark in missingTrainMarks)
                    {
                        if (connectingTrains.Any(x => x.StartTime > missingTrainMark.EndTime))
                        {
                            train.AddMistake(new Mistake($"{MistakeMessage}{missingTrainMark.TrainNumber}", $"", MistakeType, new string[] { missingTrainMark.Id }, MistakeGroup));
                        }
                    }
                }
            }

        }
    }
}
