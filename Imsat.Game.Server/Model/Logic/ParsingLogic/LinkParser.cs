using Imsat.Formats.Udx;
using Imsat.Formats.Udx.ProxiesApi.EntityProxy;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Settings;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;

namespace Imsat.Game.Model.Logic.LinkHandlers
{
    class LinkParser
    {
        private readonly string[] _strPatterns;
        private readonly LinksService _linkService;
        private readonly SchemeData _settings;
        private readonly RailwayTrackFactory _railwayTrackFactory;

        public LinkParser(PageProxy pageProxy, SchemeData settings, string[] patterns)
        {
            _linkService = LinksService.CreateFromPage(pageProxy);
            _settings = settings;
            _strPatterns = patterns;

            _railwayTrackFactory = new RailwayTrackFactory();
        }

        public bool TryParseLinks(BslDBElementProxy dBElementProxy, out Position position)
        {
            position = default(Position);
            var linkPoints = _linkService.EnumerateLinks().Where(x => x.Item1.Id == dBElementProxy.Id || x.Item2.Id == dBElementProxy.Id);
            if (!linkPoints.Any())
            {
                return false;
            }
            DefindeTimeLines(linkPoints, out string startLine, out string endLine, out string truck);

            if (truck != null || startLine != null || endLine != null)
            {
                position = new Position
                {
                    StartTime = LineToTime(startLine),
                    EndTime = LineToTime(endLine),
                    RailwayTrack = _railwayTrackFactory.GetRailwayTrack(truck)
                };
                return true;
            }
            return false;
        }
        private void DefindeTimeLines(IEnumerable<Tuple<LinkPoint, LinkPoint>> linkPoints, out string startLine, out string endLine, out string track)
        {
            startLine = null;
            endLine = null;
            track = null;
            foreach (var point in linkPoints)
            {
                if (TryGetFitLink(point, out Tuple<string, string> lps))
                {
                    if (lps.Item1 == "LP1")
                    {
                        startLine = lps.Item2;
                    }
                    else if (lps.Item1 == "LP2")
                    {
                        endLine = lps.Item2;
                    }

                    if (track == null)
                    {
                        track = lps.Item2;
                    }
                }
            }
        }

        private bool TryGetFitLink(Tuple<LinkPoint, LinkPoint> linkPoint, out Tuple<string, string> lps)
        {
            if (CheckMatch(linkPoint.Item1.Lp))
            {
                lps = new Tuple<string, string>(linkPoint.Item2.Lp, linkPoint.Item1.Lp);
                return true;
            }
            if (CheckMatch(linkPoint.Item2.Lp))
            {
                lps = new Tuple<string, string>(linkPoint.Item1.Lp, linkPoint.Item2.Lp);
                return true;
            }
            lps = null;
            return false;
        }

        private bool CheckMatch(string input)
        {
            foreach (var pattern in _strPatterns)
            {
                if (new Regex(pattern).IsMatch(input))
                    return true;
            }
            return false;
        }

        private TimeSpan? LineToTime(string timeLine)
        {
            if (timeLine == null)
                return null;
            var startLine = int.Parse(timeLine.Split('_')[1]);
            return _settings.Begin + TimeSpan.FromMinutes(startLine * _settings.TimeLineDuration);
        }       
    }
}
