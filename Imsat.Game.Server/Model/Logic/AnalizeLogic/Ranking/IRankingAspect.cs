using Imsat.Game.DTO;


namespace Imsat.Game.Model.AnalizeLogic.Ranking
{
    interface IRankingAspect
    {
        RankingAspectType Type { get; }
        string Name { get; }
        double MaxScorePenalty { get; }
        double GetLostScore();
    }
}
