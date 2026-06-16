using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second
{
    class ParameterCountUnloading : ICalculatedParameter
    {
        private readonly OperationCatalog _operationCatalog;
        public ParameterType Type => ParameterType.CountUnloading;
        public ParameterGroup Group => ParameterGroup.Old;
        public string Title => "Выгрузка";
        public string Measure => "вагон";
        public object Value { get; private set; }
        public ParameterCountUnloading(OperationCatalog operationCatalog)
        {
            this._operationCatalog = operationCatalog;
        }
        public void Calculate()
        {
            var wagons = 35;
            var unloadingOperations = _operationCatalog.GetOperations<UnloadingOperation>();
            Value = unloadingOperations.Count() * wagons;
        }
    }
}
