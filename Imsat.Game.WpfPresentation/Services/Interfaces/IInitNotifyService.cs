using Imsat.Services;

namespace Imsat.Game.WpfPresentation.Services.Interfaces
{
    public interface IInitNotifyService
    {
        void Init(IPopupNotifyService notifyService);
    }
}
