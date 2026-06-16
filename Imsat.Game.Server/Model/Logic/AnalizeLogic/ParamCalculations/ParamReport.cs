using System;
using System.Collections.Generic;
using System.Text;
using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters;

namespace Imsat.Game.Model.AnalizeLogic.ParamCalculations
{
    public class ParamReport
    {
        public List<ICalculatedParameter> Parameters { get; set; }

        public virtual T GetCalculatedParameter<T>() where T : ICalculatedParameter
        {
            foreach (ICalculatedParameter parameter in Parameters)
            {
                if (parameter is T result)
                {
                    return result;
                }
            }
            return default;
        }
        public virtual ICalculatedParameter GetCalculatedParameter(Type paramType)
        {
            foreach (ICalculatedParameter parameter in Parameters)
            {
                if (parameter.GetType() == paramType)
                {
                    return parameter;
                }
            }
            throw new Exception();
        }

    }
}
