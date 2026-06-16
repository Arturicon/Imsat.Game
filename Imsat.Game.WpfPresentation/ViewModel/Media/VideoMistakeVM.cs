using GalaSoft.MvvmLight;
using Imsat.Game.WpfPresentation.Media;
using System.IO;

namespace Imsat.Game.WpfPresentation.ViewModel.Media
{
    internal class VideoMistakeVM : ViewModelBase
    {
        private string _videoPath;
        private string _mistake;
        public string Mistake
        {
            get { return _mistake; }
            set { _mistake = value; RaisePropertyChanged(); }
        }

        public string VideoPath
        {
            get { return _videoPath; }
            set { _videoPath = value; RaisePropertyChanged(); }
        }

        public VideoMistakeVM(VideoMistakePack pack)
        {
            Mistake = $"{pack.MistakeText} !";
            VideoPath = Path.Combine("Samples/Video", pack.VideoPath);
        }
    }
}
