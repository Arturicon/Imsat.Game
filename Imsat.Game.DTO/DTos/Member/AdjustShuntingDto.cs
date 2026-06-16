using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;


namespace Imsat.Game.DTO
{
    public class AdjustShuntingDto 
    {
        public string Train {  get; set; }
        public ObservableCollection<RailwayTrack> LoadingRailways { get; set; } = new ObservableCollection<RailwayTrack>();

    }
}
