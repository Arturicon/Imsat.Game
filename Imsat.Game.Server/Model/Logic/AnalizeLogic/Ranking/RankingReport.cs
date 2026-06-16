using System.Collections.Generic;

namespace Imsat.Game.Model.AnalizeLogic.Ranking
{
    public class RankingReport
    {
        public string MemberName { get; set; }
        public double Score { get; set; }
        public List<RankAspect> Details { get; set; } = new List<RankAspect>();
    }

    public class RankAspect
    {
        public RankAspect(string name, double score)
        {
            Name = name;
            Score = score;
        }

        public string Name { get; set; }
        public double Score { get; set; }
    }
}
