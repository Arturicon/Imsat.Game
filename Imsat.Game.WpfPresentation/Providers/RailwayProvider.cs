using Imsat.Game.DTO;
using System.Collections.ObjectModel;
using System.Text;

namespace Imsat.Game.WpfPresentation
{
    public class RailwayProvider
    {
        public ObservableCollection<RailwayTrack> RailTrackOptions { get; set; } 

        public RailwayProvider() 
        {
            RailTrackOptions = new ObservableCollection<RailwayTrack>()
            {
                RailwayTrack.Factory_1, RailwayTrack.Factory_2, RailwayTrack.Factory_3, RailwayTrack.Factory_4
            };
        }

        public ObservableCollection<RailwayTrack> GetOptions()
        {
            return RailTrackOptions;
        }
    }
}
