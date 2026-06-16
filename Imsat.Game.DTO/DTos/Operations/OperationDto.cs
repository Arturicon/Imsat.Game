using System;
using System.Collections.Generic;
using System.Linq;

namespace Imsat.Game.DTO
{
    [Serializable]
    public class OperationDto 
    {
        public bool Active { get; set; }
        public string Station { get; set; }
        public TimeSpan ScheduleTime { get; set; }
        public string TrainNumber { get; set; }
        public TimeSpan? StartTime {  get; set; }
        public TimeSpan? EndTime { get; set; }
        public TimeSpan? Duration { get; set; }
        public bool IsCorrectness { get; set; }
        public RailwayTrack RailwayTrack { get; set; }
        public OperationApplicability Applicability { get; set; }
        public OperationType OperationType { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
        public List<MistakeDto> Mistakes { get; set; } = new List<MistakeDto>();
 
    }
}
