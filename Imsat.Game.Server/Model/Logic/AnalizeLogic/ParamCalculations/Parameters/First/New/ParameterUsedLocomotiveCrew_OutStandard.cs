using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First.New
{
    internal class ParameterUsedLocomotiveCrew_OutStandard : ICalculatedParameter
    {
        private readonly OperationCatalog _catalog;
        public ParameterType Type => ParameterType.OutRatioUsedLocomotiveCrew;
        public ParameterGroup Group => ParameterGroup.New;
        public string Title => "Количество не задействованных локомотивных бригад";
        public string Measure => "бригада";
        public object Value { get; private set; }
        public ParameterUsedLocomotiveCrew_OutStandard(OperationCatalog catalog)
        {
            _catalog = catalog;
        }
        public void Calculate()
        {
            var allLocoCrew = _catalog.GetOperations<TrainMarkOperation>().Where(x => x.IsArrival).Count(); //i think loco crew has to be the same as arrival marks 
            Value = allLocoCrew - _catalog.GetOperations<LocoCrewArrivalOperation>().Count();
        }
    }
}
