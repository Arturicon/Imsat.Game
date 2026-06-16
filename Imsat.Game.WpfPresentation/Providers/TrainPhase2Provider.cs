using Imsat.Game.DTO;
using System.Collections.ObjectModel;

namespace Imsat.Game.WpfPresentation
{
    public class TrainPhase2Provider
    {
        public ObservableCollection<TrainType> TrainsOptions { get; set; } = new ObservableCollection<TrainType>
        {
            TrainType.UsualTrain, TrainType.P2ShuntingTrain
        };

        public ObservableCollection<TrainType> GetOptions()
        {
            return TrainsOptions;
        }
    }
}
