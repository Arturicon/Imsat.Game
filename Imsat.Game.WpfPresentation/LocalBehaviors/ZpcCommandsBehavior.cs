using Imsat.Collections.Generic;
using Imsat.Controls.Wpf.ImControls;
using Imsat.Services;
using Imsat.Wpf.Behaviors;
using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Imsat.Game.WpfPresentation.LocalBehaviors
{
    public class ZpcCommandsBehavior : LoadedBehavior<ZoomAndPanControl>
    {
        public ZpcCommandsBehavior() {
            CmdScale100Percent = CommandFactory.CreateCommand(() =>
            {
                AssociatedObject?.AnimatedZoomTo(1);
            }, false);
            CmdStepIncreaseScale = CommandFactory.CreateCommand(() =>
            {
                if (null == AssociatedObject) return;
                var newScale = AvaliableScales.FirstOrDefault(x => x > AssociatedObject.ContentScale);
                if (0 == newScale) return;
                AssociatedObject?.AnimatedZoomTo(newScale);
            }, false);
            CmdStepDecreaseScale = CommandFactory.CreateCommand(() =>
            {
                if (null == AssociatedObject) return;
                var newScale = AvaliableScales.Reverse().FirstOrDefault(x => x < AssociatedObject.ContentScale);
                if (0 == newScale) return;
                AssociatedObject?.AnimatedZoomTo(newScale);
            }, false);
            CmdZoomToFit = CommandFactory.CreateCommand(async () =>
            {
                if (null == AssociatedObject) return;
                await AssociatedObject.AnimatedScaleToFit();
            }, false);
        }
        public IReadOnlyList<double> AvaliableScales { get; } = Enumerable.Range(1, 50).Select(x => .1 * x).ToReadOnlyList();
        public double MinScale => AvaliableScales.First();
        public double MaxScale => AvaliableScales.Last();

        protected override void AttachLoaded()
        {
            base.AttachLoaded();            
        }
        
        

        public ICommand CmdScale100Percent { get; }
        public ICommand CmdStepIncreaseScale { get; }
        public ICommand CmdStepDecreaseScale { get; }
        public ICommand CmdZoomToFit { get; }
        

    }

}
