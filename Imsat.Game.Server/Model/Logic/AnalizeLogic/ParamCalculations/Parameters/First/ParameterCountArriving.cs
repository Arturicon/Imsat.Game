using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First
{
    public class ParameterCountArriving : ICalculatedParameter
    {
        private readonly TrainCatalog _trainReport;
        public ParameterType Type => ParameterType.CountArriving;
        public ParameterGroup Group => ParameterGroup.Old;
        public string Title => "Количество поездов принятых на станцию";
        public string Measure => "поезд";
        public object Value { get; private set; }

        public ParameterCountArriving(TrainCatalog trainReport)
        {
            _trainReport = trainReport;
        }

        public void Calculate()
        {
            Value = _trainReport.Trains.Where(x => x.Contains<ArrivalOperation>()).Count();
        }
    }
}
