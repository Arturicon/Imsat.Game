using System;


namespace Imsat.Game.DTO
{
    public class AdjustTrainMarkDto 
    {
        public string Title {  get; set; }
        public TimeSpan Time {  get; set; }
        public TrainType TrainType {  get; set; }
        public RailwayTrack LoadingTrackOne { get; set; }
        public RailwayTrack LoadingTrackTwo {  get; set; }

        public AdjustTrainMarkDto Clone()
        {
            return MemberwiseClone() as AdjustTrainMarkDto;
        }
    }
}
