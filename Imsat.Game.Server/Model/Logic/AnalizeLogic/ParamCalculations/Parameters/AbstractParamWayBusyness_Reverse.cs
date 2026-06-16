using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using System;
using System.Linq;
namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters
{
    abstract class AbstractParamWayBusyness_Reverse : ICalculatedParameter
    {
        private readonly OperationCatalog _operationCatalog;
        private readonly SchemeData _settings;
        protected RailwayTrack _railwayTrack;

        public abstract string Title { get; }
        public string Measure => "%";
        public object Value { get; private set; }
        public abstract ParameterType Type { get; }
        public ParameterGroup Group => ParameterGroup.New;

        public AbstractParamWayBusyness_Reverse(OperationCatalog operationCatalog, SchemeData settings)
        {
            _operationCatalog = operationCatalog;
            _settings = settings;
        }
        public void Calculate()
        {
            var railway = _operationCatalog.GetNonApplicabilityOperations<IOperation>().Where(x => x.RailwayTrack == _railwayTrack);

            var sumTime = TimeSpan.Zero;
            foreach (var operation in railway)
            {
                sumTime += (TimeSpan)operation.Duration;
            }
            var value = 100 - sumTime.TotalMinutes / _settings.WorkShift.TotalMinutes * 100;
            Value = Math.Round(value, 2);
        }
    }
}
