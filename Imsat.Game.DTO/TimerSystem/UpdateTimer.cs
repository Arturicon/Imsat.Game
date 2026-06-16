using System.Timers;

namespace Imsat.Game.DTO.Types
{
    public class UpdateTimer
    {
        private readonly TimerScript _timerScript = new TimerScript();

        public event ElapsedEventHandler ElapsedEvent
        {
            add { _timerScript.ElapsedEvent += value; }
            remove { _timerScript.ElapsedEvent -= value; }
        }


        public void SetUpdateTimer(bool isOn, double minute = 1)
        {
            if (isOn)
                _timerScript.StartTimer(minute * 60);
            else
                _timerScript.StopTimer();
        }
    }
}
