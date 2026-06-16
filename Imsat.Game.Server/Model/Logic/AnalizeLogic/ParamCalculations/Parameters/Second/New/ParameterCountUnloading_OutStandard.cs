using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second.New
{
    internal class ParameterCountUnloading_OutStandard : ICalculatedParameter
    {
        private readonly OperationCatalog _operationCatalog;
        private readonly ParamStandardSettings _settings;

        public ParameterType Type => ParameterType.OutCountUnloading;
        public ParameterGroup Group => ParameterGroup.New;
        public string Title => "На сколько процентов не выполнен план по выгрузке";
        public string Measure => "%";
        public object Value { get; private set; }
        public ParameterCountUnloading_OutStandard(OperationCatalog operationCatalog, ParamStandardSettings settings)
        {
            _operationCatalog = operationCatalog;
            _settings = settings;
        }
        public void Calculate()
        {
            var wagons = 35;
            var unloadingOperations = _operationCatalog.GetOperations<UnloadingOperation>();
            var unloading = (unloadingOperations.Count() * wagons * 100) / _settings.UnloadingStandard;
            Value = 100 - unloading;
        }
    }
}
