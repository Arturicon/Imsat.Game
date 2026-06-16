using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First
{
    class ParameterUsedTrainMark : ICalculatedParameter
    {
        private readonly OperationCatalog _catalog;
        private readonly TrainCatalog _trainCatalog;

        public ParameterUsedTrainMark(OperationCatalog catalog, TrainCatalog trainCatalog)
        {
            _catalog = catalog;
            _trainCatalog = trainCatalog;
        }
        public ParameterType Type => ParameterType.RatioUsedTrainMark;
        public ParameterGroup Group => ParameterGroup.Old;
        public string Title => "Использование \"ниток\" графика";
        public string Measure => "нитка";
        public object Value { get; private set; }

        public void Calculate()
        {
            var marks = _catalog.GetOperations<TrainMarkOperation>().Where(x => !x.Mistakes.Any());
            var departures = _trainCatalog.CorrectTrains.Select(x => x.GetOperation<DepartureOperation>());
            int markCount = 0;

            foreach (var departure in departures)
            {
                if (!string.IsNullOrEmpty(departure.TrainNumber) && marks.Any(x => x.TrainNumber == departure.TrainNumber))
                {
                    markCount++;
                }
            }
            Value = markCount;
        }
    }
}
