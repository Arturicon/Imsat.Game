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

namespace Imsat.Game.WpfPresentation.View.Settings
{
    /// <summary>
    /// Interaction logic for Uc_ShuntingCell.xaml
    /// </summary>
    public partial class Uc_ShuntingCell : UserControl
    {
        public Uc_ShuntingCell()
        {
            InitializeComponent();
        }

        private void but_Click(object sender, RoutedEventArgs e)
        {
            popup.IsOpen = true;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
