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
    /// Interaction logic for Uc_ResultStatistics.xaml
    /// </summary>
    public partial class Uc_ResultStatistics : UserControl
    {
        public Uc_ResultStatistics()
        {
            InitializeComponent();
        }

        //это костыль, чтобы таблица параметров выглядела нормально, после выполнения расчета пока находимся на другой вкладке 
        private void TabItem_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Uc_ParamTable.Instance.BuildParamTable();
        }
    }
}
