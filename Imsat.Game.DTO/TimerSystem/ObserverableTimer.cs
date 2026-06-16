using System;
using System.Threading;
using System.Timers;

namespace Imsat.Game.DTO.Types
{
    public class ObserverableTimer
    {
        private double _secondsLeft;
        private double _secondsPassed;
        private TimerScript _timerScript;

        public event Action<TimeEventArgs> SecondsElapsedEvent;

        public event Action<TimeEventArgs> MinuteElapsedEvent;
        public event Action ElapsedEvent;

        object locker = new object();


        public bool IsStarting { get; private set; }
        public TimeSpan TimeElapsed => TimeSpan.FromSeconds(_secondsPassed); 
        public TimeSpan TimeLeft => TimeSpan.FromSeconds(_secondsLeft);
        public TimeSpan Duration { get; private set; }

        public ObserverableTimer(TimeSpan time)
        {
            Duration = time;
            _secondsLeft = time.TotalSeconds;
        }

        public void Start()
        {
            if (IsStarting)
                return;
            _timerScript = new TimerScript();          
            _timerScript.ElapsedEvent += TimerUpdate;
            _timerScript.StartTimer(1, true);
            IsStarting = true;
        }

        public void Stop()
        {
            if (!IsStarting)
                return;
            _timerScript.ElapsedEvent -= TimerUpdate;
            _timerScript.StopTimer();
            IsStarting = false;
        }

        public void Reset()
        {
            _secondsPassed = 0;
            _secondsLeft = Duration.TotalSeconds;
        }

        private void TimerUpdate(object sender, ElapsedEventArgs e)
        {
            lock (locker)
            {
                if (_secondsLeft > 0)
                {
                    _secondsLeft = Math.Max(0, _secondsLeft - 1);
                    _secondsPassed++;
                }
                else
                {
                    _timerScript.ElapsedEvent -= TimerUpdate;
                    _timerScript.StopTimer();
                    IsStarting = false;
                    ElapsedEvent?.Invoke();
                }

                SecondsElapsedEvent?.Invoke(GetTimeArgs());

                if (_secondsPassed % 60 == 0)
                    MinuteElapsedEvent?.Invoke(GetTimeArgs());
            }
        }

        private TimeEventArgs GetTimeArgs()
        {
            return new TimeEventArgs
            {
                PassedTime = TimeSpan.FromSeconds(_secondsPassed),
                LeftTime = TimeSpan.FromSeconds(_secondsLeft),
            };
        }

    }
    public class TimeEventArgs
    {
        public TimeSpan PassedTime { get; set; }
        public TimeSpan LeftTime { get; set; }
    }
}
