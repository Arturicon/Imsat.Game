using Imsat.Game.DTO;


namespace Imsat.Game.Model.Logic.LinkHandlers
{
    class RailwayTrackFactory
    {
        public RailwayTrack GetRailwayTrack(string input)
        {
            if (input.Contains("track"))
            {
                return (RailwayTrack)int.Parse(input[0].ToString());
            }
            else if (input.Contains("peregonTop"))
            {
                return RailwayTrack.PeregonTop;
            }
            else if (input.Contains("peregonBottom"))
            {
                return RailwayTrack.PeregonBottom;
            }
            else if(input.Contains("signalist"))
            {
                return RailwayTrack.Signalist;
            }
            else if(input.Contains("ptoBrigade"))
            {
                return RailwayTrack.PtoBrigade;
            }
            else if (input.Contains("pkoBrigade"))
            {
                return RailwayTrack.PkoBrigade;
            }
            else if (input.Contains("sostPoezdov"))
            {
                return RailwayTrack.SostPoezdov;
            }
            else if(input.Contains("ps_"))
            {
                return RailwayTrack.Receiver;
            }
            else if(input.Contains("manLoc"))
            {
                return RailwayTrack.Shunting;
            }
            else if (input.Contains("zavod"))
            {
                switch (input[5])
                {
                    case '1': return RailwayTrack.Factory_1;
                    case '2': return RailwayTrack.Factory_2;
                    case '3': return RailwayTrack.Factory_3;
                    case '4': return RailwayTrack.Factory_4;
                    default: return RailwayTrack.Default;
                }
            }
            else
            {
                return RailwayTrack.Default;
            }
        }
    }
}
