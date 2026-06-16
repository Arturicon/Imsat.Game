using System;

namespace Imsat.Game.DTO
{
    //данные читаемые со схемы
    public class SchemeDataDto
    {
        public string StationName { get; set; }
        public string Id { get; set; }
        public TimeSpan Begin { get; set; }
        public float TimeLineDuration { get; set; } //time between time lines
        public int LocomotiveCrew { get; set; }
        public TimeSpan WorkShift { get; set; }
    }
}
