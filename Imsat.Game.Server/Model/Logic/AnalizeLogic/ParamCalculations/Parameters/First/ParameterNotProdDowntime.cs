using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using System;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First
{
    class ParameterNotProdDowntime : ICalculatedParameter
    {
        private readonly TrainCatalog _trainReport;

        public string Title => "Непроизводительное время использования инфраструктуры станции";
        public string Measure => "мин.";
        public object Value { get; private set; }

        public ParameterType Type => ParameterType.NotProdDowntime;
        public ParameterGroup Group => ParameterGroup.Old;
        public ParameterNotProdDowntime(TrainCatalog trainReport)
        {
            _trainReport = trainReport;
        }

        public void Calculate()
        {
            var sumTime = TimeSpan.Zero;
            foreach (var train in _trainReport.CorrectTrains)
            {
                var operations = train.GetOperations<IOperation>().Where(x => !(x is ChangingCrewOperation)).ToList();
                for (var i = 0; i < operations.Count(); i++)
                {
                    if (i + 1 < operations.Count())
                        sumTime += (TimeSpan)(operations[i + 1].StartTime - operations[i].EndTime);
                }
            }
            var time = sumTime != TimeSpan.Zero ? TimeSpan.FromMinutes(sumTime.TotalMinutes / _trainReport.CorrectTrains.Count()) : TimeSpan.Zero;
            Value = Math.Round(time.TotalMinutes, 2);
        }
    }
}
