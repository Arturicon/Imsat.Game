using Imsat.Controls.Wpf.ImControls;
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
    /// Логика взаимодействия для OrderRulesModelView.xaml
    /// </summary>
    public partial class OrderRulesModelView : UserControl
    {
        public OrderRulesModelView()
        {
            InitializeComponent();
        }
        public static readonly DependencyProperty CanEditProperty =
            DependencyProperty.Register("CanEdit", typeof(bool), typeof(OrderRulesModelView),
                                        new FrameworkPropertyMetadata(true));
        public bool CanEdit
        {
            get => (bool)GetValue(CanEditProperty);
            set => SetValue(CanEditProperty, value);
        }
        public static readonly DependencyProperty IsShowSeparatorsProperty =
            DependencyProperty.Register("IsShowSeparators", typeof(bool), typeof(OrderRulesModelView),
                                        new FrameworkPropertyMetadata(true));
        public bool IsShowSeparators
        {
            get => (bool)GetValue(IsShowSeparatorsProperty);
            set => SetValue(IsShowSeparatorsProperty, value);
        }
        public static readonly DependencyProperty CanDeleteProperty =
            DependencyProperty.Register("CanDelete", typeof(bool), typeof(OrderRulesModelView),
                                        new FrameworkPropertyMetadata(true));
        public bool CanDelete
        {
            get => (bool)GetValue(CanDeleteProperty);
            set => SetValue(CanDeleteProperty, value);
        }
        public static readonly DependencyProperty BlockDefinitionsProperty =
            DependencyProperty.Register("BlockDefinitions", typeof(ICollection<BlockDefinitionViewModel>), typeof(OrderRulesModelView),
                                        new FrameworkPropertyMetadata(new BlockDefinitionViewModel[0]));
        public ICollection<BlockDefinitionViewModel> BlockDefinitions
        {
            get => (ICollection<BlockDefinitionViewModel>)GetValue(BlockDefinitionsProperty);
            set => SetValue(BlockDefinitionsProperty, value);
        }
        public static readonly DependencyProperty ModelProperty =
            DependencyProperty.Register("Model", typeof(AbstractRuleViewModel), typeof(OrderRulesModelView),
                                        new FrameworkPropertyMetadata(null));
        public AbstractRuleViewModel Model
        {
            get => (AbstractRuleViewModel)GetValue(ModelProperty);
            set => SetValue(ModelProperty, value);
        }
    }
}
