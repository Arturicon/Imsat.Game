using System;
using System.Collections;
using System.Collections.Generic;


namespace Imsat.Game.DTO
{
    [Serializable]
    public class TrainDto
    {
        public string Number { get; set; }
        public TrainType TrainType { get; set; }
        public RailwayTrack RailwayTrack { get; set; }
        public TimeSpan? StartTime {  get; set; }
        public TimeSpan? EndTime { get; set; } 
        public bool IsCorrect { get; set; }
        public bool IsStructureCorrectness { get; set; }
        public List<MistakeDto> Mistakes { get; set; } = new List<MistakeDto>();

        public List<OperationDto> Operations = new List<OperationDto>(); //?

        public string Name { get; set; }
        public OperationDto LocomotiveCrew { get; set; }
        public OperationDto LocomotiveTechService { get; set; }
        public OperationDto ChangingCrew { get; set; }
    }
}
