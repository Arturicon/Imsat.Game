using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;



namespace Imsat.Game.WpfPresentation.Media
{
    public class VideoMistakePack
    {
        private readonly MistakeType _mistake;
        private readonly string _videoPath;

        public VideoMistakePack(MistakeType mistake, string videoPath)
        {
            _mistake = mistake;
            _videoPath = videoPath;
        }

        public string MistakeText => _mistake.GetDescription();
        public string VideoPath => _videoPath;
    }
}
