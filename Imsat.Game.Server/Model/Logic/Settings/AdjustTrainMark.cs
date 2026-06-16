using Imsat.Game.DTO;
using Imsat.Game.Model.Utilities;


namespace Imsat.Game.Model.Settings
{
    public class AdjustTrainMark : IClone<AdjustTrainMark>
    {
        private string _trainNumber;
        private TimeSpan _time;
        private TrainType _trainType;
        public string Title
        {
            get { return _trainNumber; }
            set { _trainNumber = value; }
        }
        public TimeSpan Time
        {
            get { return _time; }
            set { _time = value;  }
        }
        public TrainType TrainType
        {
            get { return _trainType; }
            set
            {
                _trainType = value;
            }
        }

        private RailwayTrack _loadingTrackOne;
        public RailwayTrack LoadingTrackOne
        {
            get { return _loadingTrackOne; }
            set
            {
                _loadingTrackOne = value;
            }
        }

        private RailwayTrack _loadingTrackTwo;
        public RailwayTrack LoadingTrackTwo
        {
            get { return _loadingTrackTwo; }
            set
            {
                _loadingTrackTwo = value;
            }
        }

        public AdjustTrainMark(string trainNumber, TimeSpan time)
        {
            _trainNumber = trainNumber;
            _time = time;
        }

        public AdjustTrainMark()
        {

        }

        public AdjustTrainMark Clone()
        {
            return MemberwiseClone() as AdjustTrainMark;
        }
    }
}
