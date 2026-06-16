using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Extensions;
using Imsat.Game.Model.Logic;
using System;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{

    class MistakeCheckerCorrectSchedule : IMistakeChecker
    {
        private readonly OperationCatalog _operationCatalog;
        private readonly TrainCatalog _trainCatalog;

        public MistakeGroup MistakeGroup => MistakeGroup.Conceptual;
        public MistakeType MistakeType => MistakeType.WrongSchedule;
        public string MistakeMessage => MistakeType.GetDescription();

        public MistakeCheckerCorrectSchedule(OperationCatalog operationCatalog, TrainCatalog trainCatalog)
        {
            this._operationCatalog = operationCatalog;
            this._trainCatalog = trainCatalog;
        }
        public void CheckMistakes()
        {
            var arrivalMarks = _operationCatalog.GetOperations<TrainMarkOperation>().Where(x => x.IsArrival);
            foreach (var train in _trainCatalog.Trains)
            {
                if (!train.TryGetOperation(out ArrivalOperation arrival))
                    continue;
                var mark = arrivalMarks.FirstOrDefault(x => x.TrainNumber == train.Number);
                if (mark == null)
                    train.AddMistake(new Mistake($"Время прибытия {MistakeMessage} (остановка поезда у входного сигнала!)" , "", MistakeType, new string[] { arrival.Id }, MistakeGroup));
                else if (mark.EndTime != train.StartTime)
                    train.AddMistake(new Mistake($"Время прибытия {MistakeMessage} (остановка поезда у входного сигнала!)", "", MistakeType, new string[] { mark.Id, arrival.Id }, MistakeGroup));
            }

            var departureMarks = _operationCatalog.GetOperations<TrainMarkOperation>().Where(x => !x.IsArrival);
            foreach (var train in _trainCatalog.Trains)
            {
                if (!train.TryGetOperation(out DepartureOperation departure))
                    continue;
                var mark = departureMarks.FirstOrDefault(x => x.TrainNumber == departure.TrainNumber);
                if (mark == null)
                    train.AddMistake(new Mistake($"Время отправления {MistakeMessage} (поезд не по графику!)", "", MistakeType, new string[] { departure.Id }, MistakeGroup));
                else if(mark.StartTime != train.EndTime)               
                    train.AddMistake(new Mistake($"Время отправления {MistakeMessage} (поезд не по графику!)", "", MistakeType, new string[] { mark.Id, departure.Id }, MistakeGroup));
                
            }
        }
    }
}
