using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First
{
    class ParameterUsedLocomotiveCrew : ICalculatedParameter
    {
        private readonly OperationCatalog _catalog;
        public ParameterType Type => ParameterType.RatioUsedLocomotiveCrew;
        public ParameterGroup Group => ParameterGroup.Old;
        public string Title => "Использование наряда локомотивных бригад";
        public string Measure => "бригада";
        public object Value { get; private set; }
        public ParameterUsedLocomotiveCrew(OperationCatalog catalog)
        {
            _catalog = catalog;
        }
        public void Calculate()
        {
            Value = _catalog.GetOperations<LocoCrewArrivalOperation>().Count();
        }
    }
}
