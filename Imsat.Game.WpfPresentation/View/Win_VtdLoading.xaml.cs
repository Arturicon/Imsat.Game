using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
    /// Interaction logic for Win_VtdLoading.xaml
    /// </summary>
    public partial class Win_VtdLoading : Window
    {
        public Win_VtdLoading()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var result = Validation.GetErrors(textBox);
            if (!result.Any())
            {
                this.DialogResult = true;
            }
        }
    }
}
