using Imsat.Game.WpfPresentation.Settings;
using Imsat.Services.CustomCards;
using Imsat.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Imsat.Game.WpfPresentation.Services.VtdAuthorization
{
    internal interface IVtdAuthService
    {
        bool RefineStartupSettingsFromUser(CmdStartupSettings startupSettings);
        Task<bool> InitializeAndAuthorizeVtdApi(CmdStartupSettings startupSettings);
    }
}
