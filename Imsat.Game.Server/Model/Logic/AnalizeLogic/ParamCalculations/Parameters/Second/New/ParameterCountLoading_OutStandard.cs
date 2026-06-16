using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using System;
using System.Linq;
using System.Runtime;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second.New
{
    internal class ParameterCountLoading_OutStandard : ICalculatedParameter
    {
        private readonly OperationCatalog _operationCatalog;
        private readonly ParamStandardSettings _settings;

        public string Title => "На сколько процентов не выполнен план по погрузке";
        public string Measure => "%";
        public object Value { get; private set; }

        public ParameterType Type => ParameterType.CountLoading;
        public ParameterGroup Group => ParameterGroup.New;

        public ParameterCountLoading_OutStandard(OperationCatalog operationCatalog, ParamStandardSettings settings)
        {
            _operationCatalog = operationCatalog;
            _settings = settings;
        }

        public void Calculate()
        {
            var wagons = 35;
            var loadingOperations = _operationCatalog.GetOperations<LoadingOperation>();
            var loading = (loadingOperations.Count() * wagons * 100)/ _settings.LoadingStandard;
            Value = 100 - loading;
        }
    }
}
