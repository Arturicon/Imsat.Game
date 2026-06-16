using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using System;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second
{
    class ParameterCountMOP : ICalculatedParameter
    {
        private readonly OperationCatalog _operationCatalog;
        private readonly SchemeData _settings;
        protected RailwayTrack _railwayTrack;

        public string Title => "Загрузка МОП";
        public string Measure => "%";
        public object Value { get; private set; }

        public ParameterType Type => ParameterType.CountMOP;
        public ParameterGroup Group => ParameterGroup.Old;

        public ParameterCountMOP(OperationCatalog operationCatalog, SchemeData settings)
        {
            _railwayTrack = RailwayTrack.Factory_4;
            this._operationCatalog = operationCatalog;
            this._settings = settings;
        }

       
        public void Calculate()
        {
            var railway = _operationCatalog.GetOperations<IOperation>().Where(x => x.RailwayTrack == _railwayTrack);

            var sumTime = TimeSpan.Zero;
            foreach (var operation in railway)
            {
                sumTime += (TimeSpan)operation.Duration;
            }
            var value = sumTime.TotalMinutes / _settings.WorkShift.TotalMinutes * 100;
            Value = Math.Round(value, 2);
        }
    }
}
