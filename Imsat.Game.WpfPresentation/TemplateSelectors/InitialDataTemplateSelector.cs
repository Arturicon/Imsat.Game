using Imsat.Game.DTO;
using Imsat.Game.WpfPresentation.ViewModel.Settings;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Imsat.Game.WpfPresentation.TemplateSelectors
{
    internal class InitialDataTemplateSelector : DataTemplateSelector
    {
        public DataTemplate? FirstPhase { get; set; }
        public DataTemplate? SecondPhase { get; set; }
        public DataTemplate? ThirdPhase { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            var initDataVm = item as InitialDataVM;
            switch (initDataVm.StationType)
            {
                case StationType.One:
                    return FirstPhase;
                case StationType.Two:
                    return SecondPhase;
                default: throw new InvalidOperationException();
            }
        }
    }
}
