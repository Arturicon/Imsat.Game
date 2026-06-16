using Imsat.Game.DTO.Types;
using System;
using System.Collections.Generic;
using System.Text;

namespace Imsat.Game.DTO
{
    [Serializable]
    public class CalculatedParamDto
    {
        public ParameterType ParameterType {  get; set; }
        public ParameterGroup ParameterGroup {  get; set; }
        public string Title { get; set; }
        public string Measure { get; set; }
        public object Value { get; set; }
    }
}
