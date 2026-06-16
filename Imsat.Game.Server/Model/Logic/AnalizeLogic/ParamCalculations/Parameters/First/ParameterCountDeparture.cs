using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First
{
    public class ParameterCountDeparture : ICalculatedParameter
    {
        private readonly TrainCatalog _trainReport;
        public ParameterType Type => ParameterType.CountDeparture;
        public ParameterGroup Group => ParameterGroup.Old;
        public string Title => "Количество поездов отправленных со станции";
        public object Value { get; private set; }
        public string Measure => "поезд";

        public ParameterCountDeparture(TrainCatalog trainReport)
        {
            _trainReport = trainReport;
        }

        public void Calculate()
        {
            Value = _trainReport.CorrectTrains.Where(x => x.Contains<DepartureOperation>()).Count();
        }
    }
}
