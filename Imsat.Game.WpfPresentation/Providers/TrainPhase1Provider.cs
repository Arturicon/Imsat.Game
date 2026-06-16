using Imsat.Game.DTO;
using System.Collections.ObjectModel;

namespace Imsat.Game.WpfPresentation
{
    public class TrainPhase1Provider
    {
        public ObservableCollection<TrainType> TrainsOptions { get; set; } = new ObservableCollection<TrainType>
        {
            TrainType.UsualTrain, TrainType.P1LocoServeTrain
        };

        public ObservableCollection<TrainType> GetOptions()
        {
            return TrainsOptions;
        }
    }
}
