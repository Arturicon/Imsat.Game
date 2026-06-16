using Imsat.Game.Model.Utilities;
using Imsat.Game.DTO;

namespace Imsat.Game.Model.Settings
{
    public class AdjustShunting :  IClone<AdjustShunting>
    {
        private string _train;
        public string Train
        {
            get { return _train; }
            set { _train = value; }
        }

        public List<RailwayTrack> LoadingRailways { get; set; } = new List<RailwayTrack>();

        public AdjustShunting(string train)
        {
            _train = train;
            LoadingRailways.Add(RailwayTrack.Default);
        }
        public AdjustShunting()
        {
            LoadingRailways.Add(RailwayTrack.Default);
        }
        public AdjustShunting Clone()
        {
            throw new NotImplementedException();
        }
    }
}
