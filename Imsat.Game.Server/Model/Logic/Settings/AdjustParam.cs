using System;

namespace Imsat.Game.Model.Settings
{
    public class AdjustParam 
    {
        public string Title { get; }
        public string Measurement { get; }
        public int Value { get; set; }


        public AdjustParam(string title, string measurement, int value)
        {
            Title = title;
            Measurement = measurement;
            Value = value;
        }
    }
}
