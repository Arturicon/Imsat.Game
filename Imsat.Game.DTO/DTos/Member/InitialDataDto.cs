using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Imsat.Game.DTO
{
    //данные заполняемые пользователем
    public class InitialDataDto
    {
        public List<AdjustTrainMarkDto> ArrivalMarks {  get; set; } = new List<AdjustTrainMarkDto>();
        public List<AdjustTrainMarkDto> DepartureMarks { get; set; } = new List<AdjustTrainMarkDto>();
        public Dictionary<OperationType, AdjustParamDto> OperationDuration { get; set; } = new Dictionary<OperationType, AdjustParamDto>();

        public string Station { get; set; } 
        public string Member { get; set; } 
        public StationType StationType { get; set; }

        public InitialDataDto Clone()
        {
            return new InitialDataDto
            {
                Station = Station,
                StationType = StationType,
                Member = Member,
                ArrivalMarks = ArrivalMarks.Select(x => x.Clone()).ToList(),
                DepartureMarks = DepartureMarks.Select(x => x.Clone()).ToList(),
                OperationDuration = OperationDuration.ToDictionary(x => x.Key, y => y.Value.Clone()),
            };
        }
    }
}


