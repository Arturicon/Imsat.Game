using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Extensions;
using System.Linq;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Settings;
using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    class MistakeCheckLocoCrewCount : IMistakeChecker //only for p1
    {
        private readonly OperationCatalog _operationCatalog;
        private readonly SchemeData _settings;
        private readonly MistakeReport _mistakeReport;

        public MistakeGroup MistakeGroup => MistakeGroup.Conceptual;
        public MistakeType MistakeType => MistakeType.LocoCrewCount;
        public string MistakeMessage => MistakeType.GetDescription();

        public MistakeCheckLocoCrewCount(OperationCatalog operationCatalog, SchemeData settings, MistakeReport mistakeReport)
        {
            this._operationCatalog = operationCatalog;
            this._settings = settings;
            this._mistakeReport = mistakeReport;
        }
        public void CheckMistakes()
        {
            if (_operationCatalog.GetOperations<ArrivalOperation>().Count() > _settings.LocomotiveCrew)
            {
                var arrivalIds = _operationCatalog.GetOperations<ArrivalOperation>().Select(x => x.Id);
                _mistakeReport.AddMistake(new Mistake(MistakeMessage, "Станция", MistakeType, arrivalIds, MistakeGroup));
            }
        }
    }
}
