using System.ComponentModel;

namespace Imsat.Game.WpfPresentation.ViewModel.OrderRules
{
    public enum GroupType
    {
        [Description("Последовательно")]
        Serial,
        [Description("Последовательно в любом порядке")]
        SerialAnyOrder,
        [Description("Любое")]
        Or
    }

}
