using Imsat.Services;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;

namespace Imsat.Game.WpfPresentation.ViewModel.OrderRules
{
    public class BlockRefViewModel : AbstractRuleViewModel
    {
        public BlockRefViewModel()
        {
            CmdInline = CommandFactory.CreateCommand<IList<object>>(async x => await x.OfType<GroupViewModel>().First().Inline(this, x.OfType<OrderRuleEditorViewModel>().First()), false);
        }
        private string? _name;
        public string? Name
        {
            get => _name;
            set => Set(() => Name, ref _name, value);
        }
        public ICommand CmdInline { get; private set; }
    }

}
