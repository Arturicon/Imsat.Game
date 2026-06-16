using System;
using System.Collections.Generic;

namespace Imsat.Game.DTO
{
    //данные вшитые в систему
    public class BuildDataDto
    {
        public string[] NonApplicablePatterns { get; set; }
        public string[] ApplicablePatterns { get; set; }
        public IEnumerable<Type> MistakesCheckerTypes { get; set; }
        public IEnumerable<Type> ParamTypes { get; set; }
        public Dictionary<Type, double[]> RankingAspectsInfo { get; set; }             
    }
}
