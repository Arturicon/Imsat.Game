using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using System;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First
{
    class ParameterRatioPTOLBusyness : ICalculatedParameter
    {
        private readonly OperationCatalog _catalog;
        private readonly SchemeData _settings;

        public string Title => "Загрузка ПТОЛ (слесарь по ремонту подвижного состава)";
        public string Measure => "%";
        public object Value { get; private set; }

        public ParameterType Type => ParameterType.RatioPTOLBusyness;
        public ParameterGroup Group => ParameterGroup.Old;
        public ParameterRatioPTOLBusyness(OperationCatalog catalog, SchemeData settings)
        {
            _catalog = catalog;
            _settings = settings;
        }

        public void Calculate()
        {
            var locomotiveTechServices = _catalog.GetOperations<LocomotiveTechServiceOperation>();
            var sumTime = TimeSpan.Zero;
            foreach (var operation in locomotiveTechServices)
            {
                sumTime += (TimeSpan)operation.Duration;
            }
            var value = sumTime.TotalMinutes / (_settings.WorkShift.TotalMinutes * 2) * 100;
            Value = Math.Round(value, 2);
        }
    }
}
