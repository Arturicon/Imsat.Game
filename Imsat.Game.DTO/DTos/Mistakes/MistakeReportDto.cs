using System;
using System.Collections;
using System.Collections.Generic;


namespace Imsat.Game.DTO
{
    [Serializable]
    public class MistakeReportDto
    {
        public string MemberName { get; set; }
        public string StationName { get; set; }
        public List<TrainDto> AllTrains {  get; set; }
        public List<MistakeContainerDto> OperationsWithMistake {  get; set; }
        public List<MistakeDto> OtherMistakes { get; set; }
        public string DocPath { get; set; }
        public int PageIndex { get; set; }
    }
}
