using GalaSoft.MvvmLight;
using Imsat.Services;
using System;
using System.Windows.Input;

namespace Imsat.Game.WpfPresentation.ViewModel.OrderRules
{
    public class SeparatorViewModel:ViewModelBase
    {
        public SeparatorViewModel()
        {            
            CmdNewOperation = CommandFactory.CreateCommand(() => Owner!.Insert(this, new OperationRuleViewModel()));
            CmdNewGroup = CommandFactory.CreateCommand(() => Owner!.Insert(this, new GroupViewModel()));
            CmdNewBlockRef = CommandFactory.CreateCommand(() => Owner!.Insert(this, new BlockRefViewModel()));

            CmdDrop = CommandFactory.CreateCommand<object>(x =>
            {
                switch (x)
                {
                    case OperationTypeViewModel value:
                        Owner!.Insert(this,new  OperationRuleViewModel{ Type = value});
                    break;
                    case GroupTypeViewModel value:
                        Owner!.Insert(this, new GroupViewModel { Type = value });
                        break;
                    case BlockDefinitionViewModel value:
                        Owner!.Insert(this, new BlockRefViewModel { Name = value.Name });
                        break;
                }                
            } ,false);           
        }

        

        private AbstractRuleViewModel? _prev;
        public AbstractRuleViewModel? Prev
        {
            get => _prev;
            set
            {
                if(Set(()=>Prev,ref _prev,value))RaisePropertyChanged(()=>IsFirst);
            }
        }
        private AbstractRuleViewModel? _next;
        public AbstractRuleViewModel? Next
        {
            get => _next;
            set
            {
                if (Set(() => Next, ref _next, value)) RaisePropertyChanged(() => IsLast);
            }
        }       
        public ICommand CmdDrop { get; }
        public ICommand CmdDrop2 { get; }
        public GroupViewModel? Owner { get; set; }
        public bool IsLast => null == Next;
        public bool IsFirst => null == Prev;

        public ICommand CmdNewOperation { get;  }
        public ICommand CmdNewGroup { get;  }
        public ICommand CmdNewBlockRef { get;  }        

        internal void Unbind()
        {
            Next = Prev = Owner= null;
        }
    }

}
