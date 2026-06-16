using Imsat.Game.WpfPresentation.ViewModel;
using Imsat.Services;
using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Imsat.Progress.Functional;
using System.Threading;

namespace Imsat.Game.WpfPresentation
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : MetroWindow, IPopupNotifyService
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CloseFlyoutByEscape(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape) ((Flyout)sender).IsOpen = false;
        }
        private void CloseFlyout(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is ButtonBase && !(e.OriginalSource is Button)) return;

            var f = ((Flyout)sender);

            if (f.IsPinned) return;
            f.IsOpen = false;
        }


        public async Task ShowNotification(string message, TimeSpan duration)
        {
            await NotifyControl.ShowNotification(message, duration);
        }
    }
}
