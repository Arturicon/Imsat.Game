using Imsat.Game.Model.Settings;
using System;
using System.Collections.Generic;
using System.Linq;


namespace Imsat.Game.Model.AnalizeLogic.Ranking
{
    internal class RankingCalculator
    {
        private readonly List<IRankingAspect> _rankingAspects = new List<IRankingAspect>();
        private readonly RankingFactory _aspectFactory;
        private readonly BuildData _buildData;

        public RankingCalculator(RankingFactory aspectFactory, BuildData buildData)
        {
            _aspectFactory = aspectFactory;
            _buildData = buildData;
            CreateRankingAspects();
        }

        private void CreateRankingAspects()
        {
            foreach (var aspectInfo in _buildData.RankingAspectsInfo)
            {
                _rankingAspects.Add(_aspectFactory.GetRankingAspect(aspectInfo.Key, aspectInfo.Value));
            }
        }

        public RankingReport GetRankingReport(string member)
        {
            var rankingReport = new RankingReport { MemberName = member, Score = _rankingAspects.Select(x => x.MaxScorePenalty).Sum() };
            foreach (var aspect in _rankingAspects)
            {
                var value = Math.Max(0, aspect.GetLostScore());
                rankingReport.Score -= value;
                rankingReport.Details.Add(new RankAspect(aspect.Name, value));
            }
            return rankingReport;
        }
    }
}
