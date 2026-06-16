using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using System;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second
{
    class ParameterCountLoading : ICalculatedParameter
    {
        private readonly OperationCatalog _operationCatalog;

        public string Title => "Погрузка";
        public string Measure => "вагон";
        public object Value { get; private set; }

        public ParameterType Type => ParameterType.CountLoading;
        public ParameterGroup Group => ParameterGroup.Old;

        public ParameterCountLoading(OperationCatalog operationCatalog)
        {
            this._operationCatalog = operationCatalog;
        }
        
        public void Calculate()
        {
            var wagons = 35;
            var loadingOperations = _operationCatalog.GetOperations<LoadingOperation>();
            Value = loadingOperations.Count() * wagons;
        }
    }
}
