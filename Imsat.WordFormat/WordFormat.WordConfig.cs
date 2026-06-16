namespace Imsat.Formats
{
    public partial class WordFormat
    {
        public class WordConfig
        {
            public bool Visible { get; set; } = true;
            public bool CloseAfterDone { get; set; }
            public string SavePath { get; set; }
            public bool IsAlbum { get; set; }
        }
    }
}
