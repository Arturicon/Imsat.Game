using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations
{
    class ParamReportBuilder
    {
        private readonly IEnumerable<Type> _paramTypes;
        protected ParamFactory _paramFactory;
        public ParamReportBuilder(IEnumerable<Type> paramTypes)
        {
            _paramTypes = paramTypes;
        }

        public ParamReport GetParamReport(TrainCatalog trainReport, OperationCatalog operationCatalog, StationSettings fieldSettings, ParamStandardSettings standardSettings)
        {
            _paramFactory = new ParamFactory(trainReport, operationCatalog, fieldSettings, standardSettings);
            var calculatedParams = new List<ICalculatedParameter>();
            foreach (var paramType in _paramTypes)
            {
                var param = _paramFactory.GetCalculatedParam(paramType);
                param.Calculate();
                calculatedParams.Add(param);
            }
            return new ParamReport
            {
                Parameters = calculatedParams.ToList(),
            };
        }
    }
}
