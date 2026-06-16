using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Extensions;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{

    class MistakeCheckMark : IMistakeChecker
    {
        private readonly OperationCatalog _operationCatalog;
        private readonly InitialData _elementsSettings;

        public MistakeType MistakeType => MistakeType.WrongMark;
        public string MistakeMessage => MistakeType.GetDescription();
        public MistakeGroup MistakeGroup => MistakeGroup.Conceptual;

        public MistakeCheckMark(OperationCatalog operationCatalog, InitialData elementsSettings)
        {
            this._operationCatalog = operationCatalog;
            this._elementsSettings = elementsSettings;
        }
        public void CheckMistakes()
        {
            var arrivalMarks = _operationCatalog.GetOperations<TrainMarkOperation>().Where(x => x.IsArrival);
            foreach (var arrival in arrivalMarks)
            {
                if (!_elementsSettings.ArrivalMarks.Any(x => x.Title == arrival.TrainNumber))
                {
                    var mistake = new Mistake(MistakeMessage, $"{arrival.Name} №{arrival.TrainNumber}", MistakeType, new string[] { arrival.Id }, MistakeGroup);
                    arrival.AddMistake(mistake);
                }    
            }

            var depatureMarks = _operationCatalog.GetOperations<TrainMarkOperation>().Where(x => !x.IsArrival);
            foreach (var departure in depatureMarks)
            {
                if (!_elementsSettings.DepartureMarks.Any(x => x.Title == departure.TrainNumber))
                {
                    var mistake = new Mistake(MistakeMessage, $"{departure.Name} №{departure.TrainNumber}", MistakeType, new string[] { departure.Id }, MistakeGroup);
                    departure.AddMistake(mistake);
                }
            }
        }
    }
}
