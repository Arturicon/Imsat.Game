//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace Imsat.Game.Model.Entities
//{
//    interface IRailwayTrack
//    {
//        string Title { get;  }
//        RailwayTrackType TrackType { get; }
//    }
//    internal abstract class RailwayTrack
//    {
//        public string Title { get; protected set; }
//        public RailwayTrackType TrackType { get; protected set; }

//        public override bool Equals(object obj)
//        {
//            if (obj == null || !(obj is RailwayTrack railwayTrack)) return false;
//            return obj.GetType() == this.GetType();
//        }

//        public override int GetHashCode()
//        {
//            return Title.GetHashCode();
//        }
//    }

//    class RailwayTrackOne : RailwayTrack
//    {
//        public RailwayTrackOne() 
//        {
//            Title = "1track";
//            TrackType = RailwayTrackType.Track;
//        }
//    }
//    class RailwayTrackTwo : RailwayTrack
//    {
//        public RailwayTrackTwo()
//        {
//            Title = "2track";
//            TrackType = RailwayTrackType.Track;
//        }
//    }
//    class RailwayTrackThree : RailwayTrack
//    {
//        public RailwayTrackThree()
//        {
//            Title = "3track";
//            TrackType = RailwayTrackType.Track;
//        }
//    }
//    class RailwayTrackFour : RailwayTrack
//    {
//        public RailwayTrackFour()
//        {
//            Title = "4track";
//            TrackType = RailwayTrackType.Track;
//        }
//    }
//    class RailwayTrackFive : RailwayTrack
//    {
//        public RailwayTrackFive()
//        {
//            Title = "5track";
//            TrackType = RailwayTrackType.Track;
//        }
//    }
//    class RailwayTrackSix : RailwayTrack
//    {
//        public RailwayTrackSix()
//        {
//            Title = "6track";
//            TrackType = RailwayTrackType.Track;
//        }
//    }
//    class RailwayTrackPeregonTop : RailwayTrack
//    {
//        public RailwayTrackPeregonTop()
//        {
//            Title = "peregonTop";
//            TrackType = RailwayTrackType.Service;
//        }
//    }
//    class RailwayTrackPeregonBottom : RailwayTrack
//    {
//        public RailwayTrackPeregonBottom()
//        {
//            Title = "peregonBottom";
//            TrackType = RailwayTrackType.Service;
//        }
//    }
//    class RailwayTrackDefault : RailwayTrack
//    {
//        public RailwayTrackDefault()
//        {
//            Title = "";
//            TrackType = RailwayTrackType.Unused;
//        }
//    }

//    enum RailwayTrackType
//    {
//        Track,
//        Service,
//        Unused
//    }
//}
