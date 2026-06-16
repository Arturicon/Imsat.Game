using Imsat.Game.WpfPresentation.Services.Interfaces;
using Imsat.Services;
using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Imsat.Game.WpfPresentation
{
    internal static class DisplayDialogService
    {        
        private static readonly Dictionary<Type, object> _vmToWindowMapping = new Dictionary<Type, object>();
        private static readonly Dictionary<object, Window> _openWindows = new Dictionary<object, Window>();
        public static void RegisterPage<TVM, TPage>(Action<Window,TPage,TVM> intWnd = null) where TPage : Page, new() where TVM : class
        {
            var vmType = typeof(TVM);
            if (vmType.IsInterface)
                throw new ArgumentException("Cannot register interfaces");
            if (_vmToWindowMapping.ContainsKey(vmType))
                throw new InvalidOperationException($"Type {vmType.FullName} is already registered");
            
            _vmToWindowMapping[vmType] = new PageReg {PageType = typeof(TPage), InitWnd = intWnd==null?null:new Action<Window, Page, object>((w,p,vm)=> intWnd(w,(TPage)p,(TVM)vm))  };
        }
        private class PageReg
        {
            public Type PageType { get; set; }
            public Action<Window,Page,object> InitWnd { get; set; }
        }

        public static void Register<VM, Win>() where Win : Window, new() where VM : class
        {
            var vmType = typeof(VM);
            if (vmType.IsInterface)
                throw new ArgumentException("Cannot register interfaces");
            if (_vmToWindowMapping.ContainsKey(vmType))
                throw new InvalidOperationException($"Type {vmType.FullName} is already registered");

            _vmToWindowMapping[vmType] = typeof(Win);
        }

        public static void Unregister<VM>()
        {
            var vmType = typeof(VM);
            if (vmType.IsInterface)
                throw new ArgumentException("Cannot register interfaces");
            if (!_vmToWindowMapping.ContainsKey(vmType))
                throw new InvalidOperationException($"Type {vmType.FullName} is not registered");

            _vmToWindowMapping.Remove(vmType);
        }

        public static Window CreateWindowInstanceWithVM(object vm)
        {
            if (vm == null)
                throw new ArgumentNullException("vm");

            var vmType = vm.GetType();
            object? reg = _vmToWindowMapping[vmType];

            if (reg == null)
                throw new ArgumentException(
                    $"No registered window type for argument type {vm.GetType().FullName}");

            Window window=null;

            switch (reg)
            {
                case Type windowType:
                    {
                        window = create(windowType);
                        window.DataContext = vm;
                    }
                    break;
                case PageReg pageReg:
                    {
                        window = create(pageReg.PageType);
                        window.DataContext = vm;
                        if (null != window) pageReg.InitWnd?.Invoke(window,(Page)window.Content,vm);
                    }
                    break;
            }
            if (null == window) throw new NullReferenceException();
            
            if (window is IPopupNotifyService winNotify && vm is IInitNotifyService initNotify)
            {
                initNotify.Init(winNotify);
            }
            window.Owner = Application.Current.MainWindow;
            return window;
            Window create(Type windowType)
            {
                if (typeof(Window).IsAssignableFrom(windowType)) return (Window)Activator.CreateInstance(windowType);
                else if (typeof(Page).IsAssignableFrom(windowType))
                {
                    var window = new MetroWindow()
                    {
                        Content = (Page)Activator.CreateInstance(windowType),
                        Width = Application.Current.MainWindow.Width,
                        Height = Application.Current.MainWindow.Height,
                        Left = Application.Current.MainWindow.Left,
                        Top = Application.Current.MainWindow.Top
                    };
                    window.SetBinding(Window.TitleProperty, new Binding(nameof(Page.Title)) { Source = window.Content });
                    return window;
                }
                return null;
            }
        }
        

       
        public static void ShowPresentation(object vm)
        {
            if (vm == null)
                throw new ArgumentNullException("vm");
            if (_openWindows.ContainsKey(vm))
                throw new InvalidOperationException("UI for this VM is already displayed");
            var window = CreateWindowInstanceWithVM(vm);
            window.Show();
            _openWindows[vm] = window;
        }

        public static void HidePresentation(object vm)
        {
            if (!_openWindows.TryGetValue(vm, out Window window))
                throw new InvalidOperationException("UI for this VM is not displayed");
            window.Close();
            _openWindows.Remove(vm);
        }

        public static async Task<bool?> ShowModalPresentation(object vm)
        {
            var window = CreateWindowInstanceWithVM(vm);
            LastDialogWindow = window;
            window.Closed += (s, a) => LastDialogWindow = null;
            return await window.Dispatcher.InvokeAsync(() => window.ShowDialog());
        }
        
        public static Window LastDialogWindow { get; private set; }
    }

}
