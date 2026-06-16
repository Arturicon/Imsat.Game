namespace Imsat.Game.Server.Model.GameStorage
{
    public record EKPTDBaseStructure(int GamesAreaId, int UserGame_DocId, int UserGame_PageId)
    {
        public static string MainAreaName => "CZT_Main_Area";
    }
}

