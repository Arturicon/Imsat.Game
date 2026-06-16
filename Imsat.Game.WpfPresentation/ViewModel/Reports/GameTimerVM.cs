using ControlzEx.Standard;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.WpfPresentation.Media;
using Imsat.Game.WpfPresentation.Services;
using Imsat.Game.WpfPresentation.Services.Interfaces;
using Imsat.Game.WpfPresentation.Settings;
using System;


namespace Imsat.Game.WpfPresentation.ViewModel.Reports
{
    public class GameTimerVM : ViewModelBase
    {
        private readonly MediaManager _mediaManager;

        private string _time;


        public string Time
        {
            get { return _time; }
            set { _time = value; RaisePropertyChanged(); }
        }

        public GameTimerVM(MediaManager mediaManager, ClientGameTimer clientGameTimer)
        {
            _mediaManager = mediaManager;
            //clientGameTimer.SecondEvent += UpdateView;
            //clientGameTimer.ElapsedEvent += () =>App.Current.Dispatcher.Invoke(() => _mediaManager.PlayAudio("gudok-poezda.mp3"));
        }

        public void UpdateView(TimeSpan leftTime)
        {
            var minute = Math.Floor(leftTime.TotalMinutes);
            var sec = leftTime.Seconds;
            Time = $"{minute}:{sec.ToString("00")}";
        }
    }
}
