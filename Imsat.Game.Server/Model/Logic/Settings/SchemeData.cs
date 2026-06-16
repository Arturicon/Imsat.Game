using System;

namespace Imsat.Game.Model.Settings
{
    //данные читаемые со схемы
    public class SchemeData
    {
        public string StationName { get; }
        public string Id { get; set; }
        public TimeSpan Begin { get; set; }
        public float TimeLineDuration { get; } //time between time lines
        public int LocomotiveCrew { get; set; }
        public TimeSpan WorkShift { get; set; }

        public SchemeData(string name)
        {
            StationName = name;
            Begin = TimeSpan.FromHours(5);
            TimeLineDuration = 2;
        }
    }
}
