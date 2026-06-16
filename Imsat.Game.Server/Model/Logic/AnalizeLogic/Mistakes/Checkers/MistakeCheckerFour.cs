using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Extensions;
using System.Linq;
using Imsat.Game.Model.Logic;
using System;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{

    class MistakeCheckerFour : IMistakeChecker
    {
        private readonly OperationCatalog _operationCatalog;
        private readonly MistakeReport _mistakeReport;

        public MistakeType MistakeType => MistakeType.PlanUnperformed;
        public string MistakeMessage => MistakeType.GetDescription();
        public MistakeGroup MistakeGroup => MistakeGroup.Conceptual;
        public MistakeCheckerFour(OperationCatalog operationCatalog, MistakeReport mistakeReport)
        {
            this._operationCatalog = operationCatalog;
            this._mistakeReport = mistakeReport;
        }


        public void CheckMistakes()
        {
            var arrivalMarks = _operationCatalog.GetOperations<TrainMarkOperation>().Where(x => x.IsArrival).Count();
            if (_operationCatalog.GetOperations<ArrivalOperation>().Count() < arrivalMarks)
            {
                var arrivalIds = _operationCatalog.GetOperations<ArrivalOperation>().Select(x => x.Id);
                _mistakeReport.AddMistake(new Mistake(MistakeMessage, "Станция", MistakeType, arrivalIds, MistakeGroup));
            }
        }
    }
}
