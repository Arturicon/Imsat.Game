using Imsat.Services;
using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Imsat.Game.WpfPresentation.View
{
    /// <summary>
    /// Interaction logic for Win_SystemSetttings.xaml
    /// </summary>
    public partial class Win_SystemSetttings : MetroWindow, IPopupNotifyService
    {
        public Win_SystemSetttings()
        {
            InitializeComponent();
        }
        public async Task ShowNotification(string message, TimeSpan duration)
        {
            await NotifyControl.ShowNotification(message, duration);
        }
    }
}
