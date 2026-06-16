using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Imsat.Game.WpfPresentation
{
    /// <summary>
    /// Interaction logic for Win_Media.xaml
    /// </summary>
    public partial class Win_Media : MetroWindow
    {
        private MediaPlayer _mediaPlayer = new MediaPlayer();
        public Win_Media()
        {
            InitializeComponent();
            _mediaPlayer.Open(new Uri(@"Samples\Sounds\Сигнал.mp3", UriKind.Relative));
            _mediaPlayer.Play();
        }

        private void mePlayer_MediaFailed(object sender, ExceptionRoutedEventArgs e)
        {
            MessageBox.Show("Can't find the video");
        }

        private void mePlayer_MediaEnded(object sender, RoutedEventArgs e)
        {
            _mediaPlayer.Close();
            this.Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            _mediaPlayer.Close();
            base.OnClosed(e);
        }
    }
}
