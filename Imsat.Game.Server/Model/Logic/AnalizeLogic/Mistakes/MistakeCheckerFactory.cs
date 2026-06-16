using Imsat.Game.Model.AnalizeLogic.CheckMistakes;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Checkers;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Imsat.Game.Model.AnalizeLogic.Mistakes
{
    internal class MistakeCheckerFactory
    {
        private readonly OperationCatalog _operationCatalog;
        private readonly TrainCatalog _trainCatalog;
        private readonly MistakeReport _mistakeReport;
        private readonly StationSettings _stationSettings;

        public MistakeCheckerFactory(OperationCatalog operationCatalog, TrainCatalog trainCatalog, MistakeReport mistakeReport, StationSettings stationSettings)
        {
            _operationCatalog = operationCatalog;
            _trainCatalog = trainCatalog;
            _mistakeReport = mistakeReport;
            _stationSettings = stationSettings;
        }
        public IMistakeChecker CreateMistakeChecker(Type type)
        {
            switch (type.Name)
            {
                case nameof(MistakeCheckConnectionUncouplingAndLocoService):
                    return new MistakeCheckConnectionUncouplingAndLocoService(_trainCatalog);
                case nameof(MistakeCheckDefault):
                    return new MistakeCheckDefault(_trainCatalog);
                case nameof(MistakeCheckElementDuration):
                    return new MistakeCheckElementDuration(_operationCatalog, _stationSettings.InitialData);
                case nameof(MistakeCheckerChangeCrewControl):
                    return new MistakeCheckerChangeCrewControl(_trainCatalog);
                case nameof(MistakeCheckerFour):
                    return new MistakeCheckerFour(_operationCatalog, _mistakeReport);
                case nameof(MistakeCheckerMissingLocoService):
                    return new MistakeCheckerMissingLocoService(_trainCatalog);
                case nameof(MistakeCheckerMissingTrainP1):
                    return new MistakeCheckerMissingTrainP1(_trainCatalog, _operationCatalog);
                case nameof(MistakeCheckerMissingTrainP2):
                    return new MistakeCheckerMissingTrainP2(_trainCatalog, _operationCatalog);
                case nameof(MistakeCheckUncoupWithoutAnchors):
                    return new MistakeCheckUncoupWithoutAnchors(_trainCatalog);
                case nameof(MistakeCheckerBusyAcception):
                    return new MistakeCheckerBusyAcception(_trainCatalog);
                case nameof(MistakeCheckDepartureWithoutAnchors):
                    return new MistakeCheckDepartureWithoutAnchors(_trainCatalog);
                case nameof(MistakeCheckMark):
                    return new MistakeCheckMark(_operationCatalog, _stationSettings.InitialData);
                case nameof(MistakeCheckMarkTimes):
                    return new MistakeCheckMarkTimes(_operationCatalog, _stationSettings.InitialData);
                case nameof(MistakeCheckParallelLocoService):
                    return new MistakeCheckParallelLocoService(_trainCatalog);
                case nameof(MistakeCheckParallelOperations):
                    return new MistakeCheckParallelOperations(_trainCatalog);
                case nameof(MistakeCheckerCorrectSchedule):
                    return new MistakeCheckerCorrectSchedule(_operationCatalog, _trainCatalog);
                case nameof(MistakeCheckerDoubleArriving):
                    return new MistakeCheckerDoubleArriving(_trainCatalog);
                case nameof(MistakeCheckerDoubleDeparture):
                    return new MistakeCheckerDoubleDeparture(_trainCatalog);
                case nameof(MistakeCheckMissingMark):
                    return new MistakeCheckMissingMark(_operationCatalog, _stationSettings.InitialData, _mistakeReport);
                case nameof(MistakeCheckLocoCrewCount):
                    return new MistakeCheckLocoCrewCount(_operationCatalog, _stationSettings.SchemeData, _mistakeReport);
                case nameof(MistakeCheckTrainType):
                    return new MistakeCheckTrainType(_stationSettings.InitialData, _trainCatalog);
                case nameof(MistakeCheckLoadingWays):
                    return new MistakeCheckLoadingWays(_stationSettings.InitialData, _trainCatalog);
                default:break;
            }
            throw new Exception("Unknown type of Checker");
        }
    }
}
