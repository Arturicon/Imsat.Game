using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Imsat.Game.WpfPresentation.Services
{
    public class ClientGameTimer
    {
        public bool IsRunning { get; private set; }
        private TimeSpan _time;
        private TimeSpan _currentTime;
        private TimeSpan _elapsedTime;
        private CancellationTokenSource _timerCancellationToken;

        public event Action<TimeSpan> SecondEvent;
        public event Action ElapsedEvent;
        public bool SetTime(TimeSpan time)
        {
            if (IsRunning)
                return false;
            _time = time;
            _currentTime = _time;
            _elapsedTime = TimeSpan.Zero;
            return true;
        }

        public void Start()
        {
            if (_timerCancellationToken != null && !_timerCancellationToken.IsCancellationRequested)
                Stop();
            _timerCancellationToken = new CancellationTokenSource();
            Loop(_timerCancellationToken.Token);
        }

        public void Stop()
        {
            _timerCancellationToken.Cancel();
        }

        private async void Loop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromSeconds(1));
                _elapsedTime += TimeSpan.FromSeconds(1);
                _currentTime = _time - _elapsedTime;
                SecondEvent?.Invoke(_currentTime);
                if (_currentTime <= TimeSpan.Zero)
                {
                    ElapsedEvent?.Invoke();
                    Stop();
                }
            }

        }
    }
}
