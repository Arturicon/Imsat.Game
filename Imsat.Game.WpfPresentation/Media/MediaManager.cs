using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace Imsat.Game.WpfPresentation.Media
{
    public class MediaManager
    {
        private readonly MediaPlayer _mediaPlayer = new MediaPlayer();

        public MediaManager()
        {
            _mediaPlayer.MediaFailed += HandleMediaFailed;
        }

        
        public void PlayAudio(string soundName)
        {
            _mediaPlayer.Open(new Uri(@$"Samples\Sounds\{soundName}", UriKind.Relative));
            _mediaPlayer.Play();
        }


        public void Close() //if window has been closed?
        {
            _mediaPlayer.Close();
        }

        private void HandleMediaFailed(object sender, ExceptionEventArgs e)
        {
            MessageBox.Show("Sound failed");
        }
    }
}
