using System;
using System.Timers;

namespace Imsat.Game.DTO.Types
{
    public class TimerScript
    {
        private Timer _aTimer;
        public event ElapsedEventHandler ElapsedEvent;

        public void StartTimer(double second, bool autoReset = true)
        {
            StopTimer();
            if (second <= 0) return;

            _aTimer = new Timer(TimeSpan.FromSeconds(second).TotalMilliseconds);
            _aTimer.AutoReset = autoReset;
            _aTimer.Elapsed += InvokeElapsedEvent;
            _aTimer.Enabled = true;
            _aTimer.Start();
        }

        public void StopTimer()
        {
            if (_aTimer == null)
                return;
            _aTimer.Elapsed -= InvokeElapsedEvent;
            _aTimer.Stop();
            _aTimer.Dispose();           
        }

        private void InvokeElapsedEvent(object sender, ElapsedEventArgs e)
        {
            ElapsedEvent?.Invoke(this, e);

        }
    }
}
