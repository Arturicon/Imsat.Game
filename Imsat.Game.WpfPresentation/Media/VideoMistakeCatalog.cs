using Imsat.Game.DTO;
using System.Collections.Generic;

namespace Imsat.Game.WpfPresentation.Media
{
    public static class VideoMistakeCatalog
    {
        public static IReadOnlyDictionary<MistakeType, VideoMistakePack> VideoMistakes { get; }

        static VideoMistakeCatalog()
        {
            VideoMistakes = new Dictionary<MistakeType, VideoMistakePack>
            {
                {MistakeType.UncouplingWithoutAnchors, new VideoMistakePack(MistakeType.UncouplingWithoutAnchors, "3rd.mp4") },
                {MistakeType.DepartureWithoutAnchors, new VideoMistakePack(MistakeType.DepartureWithoutAnchors, "1st.mp4") },
                {MistakeType.BusyRailway, new VideoMistakePack(MistakeType.BusyRailway, "2nd.mp4") },
                {MistakeType.PlanUnperformed, new VideoMistakePack(MistakeType.PlanUnperformed, "4th.mp4") },
            };
        }
    }
}
