using Imsat.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Imsat.Game.WpfPresentation.ViewModel.OrderRules
{
    public class GroupViewModel : AbstractOptionalRule
    {
        public GroupViewModel()
        {
            Rules.Add(new SeparatorViewModel() { Owner = this });
            CmdDeleteChild = CommandFactory.CreateCommand<AbstractRuleViewModel>(x =>
            {
                if(null == x) return;
                if(x is SeparatorViewModel) throw new ArgumentOutOfRangeException(nameof(x));
                var ind=Rules.IndexOf(x);
                if (ind < 0) return;
                var prevSep = (SeparatorViewModel)Rules[ind-1];
                var nextSep = (SeparatorViewModel)Rules[ind+1];
                Rules.RemoveAt(ind);
                Rules.RemoveAt(ind);
                prevSep.Next = nextSep.Next;                
                nextSep.Unbind();
            }, false);
        }
        private GroupTypeViewModel _type= GroupTypeViewModel.Default;
        public GroupTypeViewModel Type
        {
            get => _type;
            set=>Set(()=>Type, ref _type, value);
        }
        public IReadOnlyCollection<GroupTypeViewModel> AvaliableTypes => GroupTypeViewModel.AvaliableTypes;

        public GroupViewModel Init(IEnumerable<AbstractRuleViewModel> rules)
        {
            Rules.Clear();
            foreach (var rule in rules) { AddRule(rule); }
            return this;
        }
        public ObservableCollection<object> Rules { get;}=new ObservableCollection<object>();
        public void AddRule(AbstractRuleViewModel rule)
        {
            if(Rules.Count == 0) Rules.Add(new SeparatorViewModel() {Owner = this });
            ((SeparatorViewModel)Rules[Rules.Count-1]).Next = rule;
            Rules.Add(rule);
            Rules.Add(new SeparatorViewModel() { Owner = this, Prev = rule });
        }
        

        public SeparatorViewModel Insert(SeparatorViewModel separator, AbstractRuleViewModel item)
        {
            var nextSep = new SeparatorViewModel() { Owner = this, Next = separator.Next, Prev = item };
            separator.Next = item;
            var ind = Rules.IndexOf(separator);
            Rules.Insert(++ind, item);
            Rules.Insert(++ind, nextSep);
            return nextSep;
        }
        private void Replace(AbstractRuleViewModel old, IEnumerable<AbstractRuleViewModel> @new)
        {
            var ind = Rules.IndexOf(old);
            if (ind < 0) return;
            var sep = (SeparatorViewModel)Rules[ind-1];
            Rules.RemoveAt(ind);
            Rules.RemoveAt(ind);
            foreach (var item in @new)
                sep = Insert(sep, item);
        }
        private void Replace(AbstractRuleViewModel old, AbstractRuleViewModel @new)            
        {
            var ind = Rules.IndexOf(old);
            if (ind < 0) return;
            Rules[ind] = @new;
            ((SeparatorViewModel)Rules[ind - 1]).Next = @new;
            ((SeparatorViewModel)Rules[ind + 1]).Prev = @new;
        }

        public async Task Inline(BlockRefViewModel item, OrderRuleEditorViewModel editor)
        {
            if (null == item) return;
            var blockDef = editor.BlockDefinitions.FirstOrDefault(x => x.Name == item.Name);
            if (null == blockDef)
            {
                await MessageService.ShowError("Не найдено описание блока");
                return;
            }
            var b = new OrderRuleViewModelFormat.Builder();
            blockDef.Invoke(b);
            b.End();
            if (null == b.Result) return;
            if (Type == GroupType.Serial && b.Result is GroupViewModel g && g.Type == GroupType.Serial && !g.Optional)
            {
                Replace(item, g.Rules.OfType<AbstractRuleViewModel>());
            }
            else
                Replace(item, b.Result);
        }

        public ICommand CmdDeleteChild { get; private set; }
    }

}
