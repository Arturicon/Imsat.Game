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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Imsat.Game.WpfPresentation.View
{
    /// <summary>
    /// Interaction logic for Uc_TrainReport.xaml
    /// </summary>
    public partial class Uc_TrainReport : UserControl
    {
        public Uc_TrainReport()
        {
            InitializeComponent();
            dg.PreviewMouseWheel += Dg_PreviewMouseWheel;
        }

        private void Dg_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            var scv = GetScrollViewerParent(sender as DependencyObject);
            scv.ScrollToVerticalOffset(scv.VerticalOffset - e.Delta);
            e.Handled = true;
        }

        private ScrollViewer GetScrollViewerParent(DependencyObject element)
        {
            if (element == null) return null;

            var parent = VisualTreeHelper.GetParent(element);
            if (parent is ScrollViewer)
            {
                return parent as ScrollViewer;
            }
            else
            {
                return GetScrollViewerParent(parent);
            }
        }
    }
}
