using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Extensions;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using System.Collections.Generic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    class MistakeCheckMarkTimes : IMistakeChecker
    {
        private readonly OperationCatalog _operationCatalog;
        private readonly InitialData _elementsSettings;

        public MistakeType MistakeType => MistakeType.WrongTime;
        public string MistakeMessage => MistakeType.GetDescription();
        public MistakeGroup MistakeGroup => MistakeGroup.Conceptual;

        public MistakeCheckMarkTimes(OperationCatalog operationCatalog, InitialData elementsSettings)
        {
            this._operationCatalog = operationCatalog;
            this._elementsSettings = elementsSettings;
        }
        public void CheckMistakes()
        {
            var arrivalMarks = _operationCatalog.GetOperations<TrainMarkOperation>().Where(x => x.IsArrival);
            foreach(var arrivalMark in arrivalMarks)
            {
                if(TryGetMistakeArrival(_elementsSettings.ArrivalMarks, arrivalMark, out Mistake mistake))
                    arrivalMark.AddMistake(mistake);
            }

            var depatureMarks = _operationCatalog.GetOperations<TrainMarkOperation>().Where(x => !x.IsArrival);
            foreach (var depatureMark in depatureMarks)
            {
                if (TryGetMistakeDeparture(_elementsSettings.DepartureMarks, depatureMark,  out Mistake mistake))
                    depatureMark.AddMistake(mistake);
            }

        }

        private bool TryGetMistakeArrival(IEnumerable<AdjustTrainMark> markSettings, TrainMarkOperation mark, out Mistake mistake)
        {
            var setting = markSettings.FirstOrDefault(x => x.Title == mark.TrainNumber);
            if (setting == null || setting.Time == mark.EndTime)
            {
                mistake = null;
                return false;
            }

            mistake = new Mistake(MistakeMessage, $"{mark.Name} №{mark.TrainNumber}", MistakeType, new string[] { mark.Id }, MistakeGroup);
            return true;
        }
        private bool TryGetMistakeDeparture(IEnumerable<AdjustTrainMark> markSettings, TrainMarkOperation mark, out Mistake mistake)
        {
            var setting = markSettings.FirstOrDefault(x => x.Title == mark.TrainNumber);
            if (setting == null || setting.Time == mark.StartTime)
            {
                mistake = null;
                return false;
            }

            mistake = new Mistake(MistakeMessage, $"{mark.Name} №{mark.TrainNumber}", MistakeType, new string[] { mark.Id }, MistakeGroup);
            return true;
        }
    }
}
