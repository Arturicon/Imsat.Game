using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Imsat.Vtd;

namespace Imsat.Game.Model.Api
{
    public interface  IVtdApi
    {
        Task<bool> Authorize(string login, string password);        
        Task<bool> Login(string token);
        bool IsAuthorized { get; }
        Task<PageInfo> GetPageInfo(int pageId);
        Task<PageData> GetPage(int pageId);
    }
}
