using Imsat.Game.WpfPresentation.ViewModel.OrderRules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    /// Логика взаимодействия для OrderRuleEditorView.xaml
    /// </summary>
    public partial class OrderRuleEditorView : UserControl
    {
        public OrderRuleEditorView()
        {
            InitializeComponent();
        }
        public static readonly DependencyProperty EditorProperty =
            DependencyProperty.Register("Editor", typeof(OrderRuleEditorViewModel), typeof(OrderRuleEditorView),
                                        new FrameworkPropertyMetadata(null));
        public OrderRuleEditorViewModel Editor
        {
            get => (OrderRuleEditorViewModel)GetValue(EditorProperty);
            set => SetValue(EditorProperty, value);
        }

        public static readonly DependencyProperty CmdSaveProperty =
            DependencyProperty.Register("CmdSave", typeof(ICommand), typeof(OrderRuleEditorView),
                                        new FrameworkPropertyMetadata(null));
        public ICommand CmdSave
        {
            get => (ICommand)GetValue(CmdSaveProperty);
            set => SetValue(CmdSaveProperty, value);
        }
        public static readonly DependencyProperty CmdExitProperty =
            DependencyProperty.Register("CmdExit", typeof(ICommand), typeof(OrderRuleEditorView),
                                        new FrameworkPropertyMetadata(null));
        public ICommand CmdExit
        {
            get => (ICommand)GetValue(CmdExitProperty);
            set => SetValue(CmdExitProperty, value);
        }
    }
}
