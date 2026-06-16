using GalaSoft.MvvmLight;
using Imsat.Game.DTO.OrderRules;
using System;
using static Imsat.Game.DTO.OrderRules.OrderRuleModel;

namespace Imsat.Game.WpfPresentation.ViewModel.OrderRules
{
    public class BlockDefinitionViewModel :ViewModelBase
    {
        private Func<IOrderRuleBuilder, string, IOrderRuleBuilder> _invoke;        

        public BlockDefinitionViewModel(string name, Func<IOrderRuleBuilder, string, IOrderRuleBuilder> invoke)
        {
            Name = name;
            _invoke = invoke;
        }

        public string Name { get; set; }
        public IOrderRuleBuilder Invoke(IOrderRuleBuilder builder)
            => _invoke(builder, Name);

        public AbstractRuleViewModel ContentPreview
        {
            get
            {
                var b = new OrderRuleViewModelFormat.Builder();
                Invoke(b);
                b.End();
                return b.Result;
            }
        }
       
    }

}
