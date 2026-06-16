using System;
using System.Collections.Generic;
using System.Text;


namespace Imsat.Game.DTO
{
    [Serializable]
    public class ParamReportDto
    {
        public List<CalculatedParamDto> Parameters { get; set; } = new List<CalculatedParamDto>();
        public CalculatedParamDto GetCalculatedParameter(ParameterType paramType)
        {
            foreach (CalculatedParamDto parameter in Parameters)
            {
                if (parameter.ParameterType == paramType)
                {
                    return parameter;
                }
            }
            throw new Exception();
        }
    }
}
