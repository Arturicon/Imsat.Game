using Imsat.Game.WpfPresentation.Settings;
using System.Threading.Tasks;

namespace Imsat.Game.WpfPresentation.Services.VtdAuthorization
{
    class TrainingVtdAuthService : IVtdAuthService
    {
        public async Task<bool> InitializeAndAuthorizeVtdApi(CmdStartupSettings startupSettings)
        {
            return true;
        }

        public bool RefineStartupSettingsFromUser(CmdStartupSettings startupSettings)
        {
            return true;
        }
    }
}
