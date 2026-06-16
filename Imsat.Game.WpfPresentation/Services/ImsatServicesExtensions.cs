using Imsat.Services;
using Imsat.Services.Dialog;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Imsat.Game.WpfPresentation.Services
{
    public static class ImsatServicesExtensions
    {        
        public static Task<bool?> Confirm(this IMessageService service,string message, string title, Action<bool?> callback = null)
        {
            lock (typeof(IMessageService))
            {
                return service.ShowMessage(message, title, "Да", "Нет", callback);
            }
        }
        public static Task<SaveFileDialogResponse> SaveFile(this IDialogService service, Action<SaveFileDialogRequest>? initRequest = null)
        {
            var saveFileDialogRequest = new SaveFileDialogRequest();
            initRequest?.Invoke(saveFileDialogRequest);
            lock (typeof(IDialogService))
            {
                return service.SaveFile(saveFileDialogRequest);
            }
        }
    }
#if NETFRAMEWORK
    public static class ImsatServicesConfigurationHelper
    {
        public static void AddImsatServices(this IServiceCollection services)
        {
            services.AddTransient((IServiceProvider x) => MessageService.Current);
            services.AddTransient((IServiceProvider x) => MessageService.CurrentCustom);
            services.AddTransient((IServiceProvider x) => DialogService.Current);
            services.AddTransient((IServiceProvider x) => DialogService.CustomCards.Current);
            services.AddTransient((IServiceProvider x) => ProgressService.Current);
            services.AddTransient((IServiceProvider x) => ApplicationLifetimeService.Current);
            services.AddTransient((IServiceProvider x) => ThemeManagerService.Current);
            services.AddTransient((IServiceProvider x) => PrintingService.Current);
            services.AddTransient((IServiceProvider x) => CommandFactory.Current);
            services.AddTransient((IServiceProvider x) => UserSelectService.Current);
            services.AddTransient((IServiceProvider x) => NavigationService.Current);
        }
    }
#endif
}
