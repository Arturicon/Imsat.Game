using Imsat.Game.DTO;
using System;


namespace Imsat.Game.Model.Entities
{
    struct Position
    {
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public RailwayTrack RailwayTrack { get; set; }
    }
}
