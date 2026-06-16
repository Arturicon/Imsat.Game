using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.Model.AnalizeLogic.CheckMistakes;
using Imsat.Game.Model.AnalizeLogic.Mistakes;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First.New;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second.New;
using Imsat.Game.Model.AnalizeLogic.Ranking;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using System;
using System.Collections.Generic;
using System.Text;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations
{
    internal class ParamFactory
    {
        private readonly TrainCatalog _trainCatalog;
        private readonly OperationCatalog _operationCatalog;
        private readonly StationSettings _fieldSettings;
        private readonly ParamStandardSettings _standardSettings;

        public ParamFactory(TrainCatalog trainReport, OperationCatalog operationCatalog, StationSettings fieldSettings, ParamStandardSettings standardSettings)
        {
            _trainCatalog = trainReport;
            _operationCatalog = operationCatalog;
            _fieldSettings = fieldSettings;
            _standardSettings = standardSettings;
        }


        public ICalculatedParameter GetCalculatedParam(Type type)
        {
            switch (type.Name)
            {
                case nameof(ParameterCountArriving):
                    return new ParameterCountArriving(_trainCatalog);
                case nameof(ParameterCountDeparture):
                    return new ParameterCountDeparture(_trainCatalog);
                case nameof(ParameterCountDowntime):
                    return new ParameterCountDowntime(_trainCatalog);
                case nameof(ParameterCountLoceCrewEfficiency):
                    return new ParameterCountLoceCrewEfficiency(_trainCatalog);
                case nameof(ParameterChangeCrewEfficiency):
                    return new ParameterChangeCrewEfficiency(_trainCatalog);
                case nameof(ParameterUsedLocomotiveCrew):
                    return new ParameterUsedLocomotiveCrew(_operationCatalog);
                case nameof(ParameterUsedTrainMark):
                    return new ParameterUsedTrainMark(_operationCatalog, _trainCatalog);
                case nameof(ParameterNotProdDowntime):
                    return new ParameterNotProdDowntime(_trainCatalog);
                case nameof(ParameterRatioPTOBusyness):
                    return new ParameterRatioPTOBusyness(_operationCatalog, _fieldSettings.SchemeData);
                //case nameof(ParameterRatioSignalistBusyness):
                //    return new ParameterRatioSignalistBusyness(_operationCatalog, _fieldSettings);
                case nameof(ParameterRatioPTOLBusyness):
                    return new ParameterRatioPTOLBusyness(_operationCatalog, _fieldSettings.SchemeData);
                case nameof(ParameterCountLoading):
                    return new ParameterCountLoading(_operationCatalog);
                case nameof(ParameterCountMOP):
                    return new ParameterCountMOP(_operationCatalog, _fieldSettings.SchemeData);
                case nameof(ParameterCountShunting):
                    return new ParameterCountShunting(_operationCatalog, _fieldSettings.SchemeData);
                case nameof(ParameterCountSignalist):
                    return new ParameterCountSignalist(_operationCatalog, _fieldSettings.SchemeData);
                case nameof(ParameterCountUnloading):
                    return new ParameterCountUnloading(_operationCatalog);
                case nameof(ParameterDowntimeOfLocalTrains):
                    return new ParameterDowntimeOfLocalTrains(_trainCatalog);
                case nameof(ParameterDowntimeOfUsualTrains):
                    return new ParameterDowntimeOfUsualTrains(_trainCatalog);
                case nameof(ParametersCountReceiver):
                    return new ParametersCountReceiver(_operationCatalog, _fieldSettings.SchemeData);
                case nameof(ParametersCountSostPoezdov):
                    return new ParametersCountSostPoezdov(_operationCatalog, _fieldSettings.SchemeData);
                case nameof(ParameterCountAccepterTrains):
                    return new ParameterCountAccepterTrains(_operationCatalog, _fieldSettings.SchemeData);


                case nameof(ParameterCountDeparture_Reverse):
                    return new ParameterCountDeparture_Reverse(_trainCatalog);
                case nameof(ParameterCountNotArriving):
                    return new ParameterCountNotArriving(_trainCatalog, _operationCatalog);
                case nameof(ParameterChangeCrewEfficiency_OutStandard):
                    return new ParameterChangeCrewEfficiency_OutStandard(_trainCatalog, _standardSettings);
                case nameof(ParameterCountDowntime_OutStandard):
                    return new ParameterCountDowntime_OutStandard(_trainCatalog, _standardSettings);
                case nameof(ParameterCountLoceCrewEfficiency_OutStandard):
                    return new ParameterCountLoceCrewEfficiency_OutStandard(_trainCatalog, _standardSettings);
                case nameof(ParameterCountSignalist_Reverse):
                    return new ParameterCountSignalist_Reverse(_operationCatalog, _fieldSettings.SchemeData);
                case nameof(ParameterRatioPTOBusyness_Reverse):
                    return new ParameterRatioPTOBusyness_Reverse(_operationCatalog, _fieldSettings.SchemeData);
                case nameof(ParameterUsedLocomotiveCrew_OutStandard):
                    return new ParameterUsedLocomotiveCrew_OutStandard(_operationCatalog);
                case nameof(ParameterCountAccepterTrains_Reverse):
                    return new ParameterCountAccepterTrains_Reverse(_operationCatalog, _fieldSettings.SchemeData);
                case nameof(ParameterCountLoading_OutStandard):
                    return new ParameterCountLoading_OutStandard(_operationCatalog, _standardSettings);
                case nameof(ParameterCountShunting_Reverse):
                    return new ParameterCountShunting_Reverse(_operationCatalog, _fieldSettings.SchemeData);
                case nameof(ParameterCountUnloading_OutStandard):
                    return new ParameterCountUnloading_OutStandard(_operationCatalog, _standardSettings);
                case nameof(ParameterDowntimeOfLocalTrains_OutStandard):
                    return new ParameterDowntimeOfLocalTrains_OutStandard(_trainCatalog, _standardSettings);
                case nameof(ParameterDowntimeOfUsualTrains_OutStandard):
                    return new ParameterDowntimeOfUsualTrains_OutStandard(_trainCatalog, _standardSettings);
                case nameof(ParametersCountReceiver_Reverse):
                    return new ParametersCountReceiver_Reverse(_operationCatalog, _fieldSettings.SchemeData);
                case nameof(ParametersCountSostPoezdov_Reverse):
                    return new ParametersCountSostPoezdov_Reverse(_operationCatalog, _fieldSettings.SchemeData);

                default:break;
            }
            throw new Exception($"Unknown type of ICalculatedParameter: {type.Name}");
        }
    }
}
