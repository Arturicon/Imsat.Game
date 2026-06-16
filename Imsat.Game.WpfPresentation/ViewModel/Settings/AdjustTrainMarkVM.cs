using GalaSoft.MvvmLight;
using System;
using Imsat.Game.DTO;

namespace Imsat.Game.WpfPresentation.ViewModel.Settings
{
    public class AdjustTrainMarkVM : ViewModelBase
    {
        private string _title;
        private TimeSpan _time;
        private TrainType _trainType;
        private RailwayTrack _loadingTrackOne;
        private RailwayTrack _loadingTrackTwo;

        public AdjustTrainMarkVM(AdjustTrainMarkDto mark)
        {
            _title = mark.Title;
            _time = mark.Time;
            _trainType = mark.TrainType;
            _loadingTrackOne = mark.LoadingTrackOne;
            _loadingTrackTwo = mark.LoadingTrackTwo;
        }

        public string Title { get => _title; set { _title = value; RaisePropertyChanged(); } }
        public TimeSpan Time
        {
            get => _time;
            set
            {
                _time = value;
                RaisePropertyChanged();
            }
        }
        public TrainType TrainType
        {
            get => _trainType; set
            {
                _trainType = value;
                RaisePropertyChanged();
            }
        }
        public RailwayTrack LoadingTrackOne
        {
            get => _loadingTrackOne; set
            {
                _loadingTrackOne = value;
                RaisePropertyChanged();
            }
        }
        public RailwayTrack LoadingTrackTwo
        {
            get => _loadingTrackTwo; set
            {
                _loadingTrackTwo = value;
                RaisePropertyChanged();
            }
        }

        public AdjustTrainMarkVM Clone()
        {
            return MemberwiseClone() as AdjustTrainMarkVM;
        }
    }
}
