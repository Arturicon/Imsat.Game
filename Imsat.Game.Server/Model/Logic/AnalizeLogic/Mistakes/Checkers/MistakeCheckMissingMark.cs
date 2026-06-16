using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Extensions;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    class MistakeCheckMissingMark : IMistakeChecker
    {
        private readonly OperationCatalog _operationCatalog;
        private readonly InitialData _elementsSettings;
        private readonly MistakeReport _mistakeReport;

        public MistakeGroup MistakeGroup => MistakeGroup.Conceptual;
        public MistakeType MistakeType => MistakeType.MissingMark;
        public string MistakeMessage => MistakeType.GetDescription();

        public MistakeCheckMissingMark(OperationCatalog operationCatalog, InitialData elementsSettings, MistakeReport mistakeReport)
        {
            this._operationCatalog = operationCatalog;
            this._elementsSettings = elementsSettings;
            this._mistakeReport = mistakeReport;
        }
        public void CheckMistakes()
        {
            var arrivalMarks = _operationCatalog.GetOperations<TrainMarkOperation>().Where(x => x.IsArrival);
            var missingArrival = _elementsSettings.ArrivalMarks.Where(x => !arrivalMarks.Any(y => y.TrainNumber == x.Title));
            foreach(var arrivalMark in missingArrival)
            {
                _mistakeReport.AddMistake(new Mistake(MistakeMessage, $"Нитка №{arrivalMark.Title}", MistakeType, new string[0], MistakeGroup));
            }

            var depatureMarks = _operationCatalog.GetOperations<TrainMarkOperation>().Where(x => !x.IsArrival);
            var missingDepature = _elementsSettings.DepartureMarks.Where(x => !depatureMarks.Any(y => y.TrainNumber == x.Title));
            foreach (var departureMark in missingDepature)
            {
                _mistakeReport.AddMistake(new Mistake(MistakeMessage, $"Нитка №{departureMark.Title}", MistakeType, new string[0], MistakeGroup));
            }
        }
    }
}
