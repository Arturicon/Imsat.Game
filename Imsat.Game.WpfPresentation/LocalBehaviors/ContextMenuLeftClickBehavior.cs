using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Data;

namespace Imsat.Game.WpfPresentation.LocalBehaviors
{
    public class ContextMenuLeftClickBehavior : Behavior<ButtonBase>
    {
        protected override void OnAttached()
        {
            base.OnAttached();

            this.AssociatedObject.Loaded += this.OnWindowLoaded;
            this.AssociatedObject.Unloaded += this.OnWindowUnloaded;
            if (AssociatedObject.IsLoaded) OnWindowLoaded(null, null);
        }

        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            this.AssociatedObject.Click += OnMouseLeftButtonUp;
        }

        private void OnWindowUnloaded(object sender, RoutedEventArgs e)
        {
            this.AssociatedObject.Click -= OnMouseLeftButtonUp; // Cannot override OnDetached(), as this is not called on Dispose. Known issue in WPF.
        }

        private static void OnMouseLeftButtonUp(object sender, RoutedEventArgs e)
        {
            if (sender is ButtonBase fe && fe.ContextMenu != null)
            {
                if (fe.ContextMenu == null)                
                    return;
                fe.ContextMenu.DataContext = fe.DataContext;
                fe.ContextMenu.IsOpen = true;
            }
        }
    }
}
