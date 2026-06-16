#define CLOUD
#define REMOTE
using Imsat.Cmd;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Imsat.Game.WpfPresentation.Settings;
using Imsat.Game.DTO;
using System.Web;
using Imsat.Com.UngredForDummies;





namespace Imsat.Game.WpfPresentation
{
public partial class App
    {
        public class MyCmdBuilder : ICmdBuilder
        {
            private Dictionary<string, Action<string>> _keys;

            public CmdStartupSettings Settings { get; }

            public MyCmdBuilder(CmdStartupSettings settings)
            {
                _keys = new Dictionary<string, Action<string>>(StringComparer.InvariantCultureIgnoreCase)
                {
                    { "Login",(v)=>Settings.Login = v},
                    { "Password",(v)=>Settings.Password =v},
                    { "Token",(v)=>Settings.VtdToken =v},
                    { "DbSchema", v=>Settings.ConnectInfo.Schema = v },
                    { "db-schema", v=>Settings.ConnectInfo.Schema = v },
                    { "Address", SetAuthAndDbServer },
                    { "Server", SetAuthAndDbServer },
                    { "Port", SetAuthAndDbPort},
                    {"pages",SetVtdPages },
                    {"path",  Path},
                    {"debug", SetDebugMode },
                    {"mode",  SetGameMode},
                    {"callback", CallbackHandler }
                };
                Settings = settings;
            }

            private void CallbackHandler(string v)
            {
                var query = new Uri(v).Query;
                var parameters = HttpUtility.ParseQueryString(query);

                string? templateId = HttpUtility.ParseQueryString(query).Get("template");
                if (!string.IsNullOrEmpty(templateId))
                    Settings.TepmlateId = Convert.ToInt32(templateId);

                //string? mode = HttpUtility.ParseQueryString(query).Get("mode");
                //if (string.IsNullOrEmpty(mode))
                var mode = new Uri(v).Authority;
                if (!string.IsNullOrEmpty(mode))
                    SetGameMode(mode);

                string? pageId = HttpUtility.ParseQueryString(query).Get("pageId");
                if (!string.IsNullOrEmpty(pageId))
                    Settings.VtdPageId = Convert.ToInt32(pageId);

                string? gameId = HttpUtility.ParseQueryString(query).Get("gameId");
                if (!string.IsNullOrEmpty(gameId))
                    Settings.GameId = Convert.ToInt32(gameId);

                string? fileId = HttpUtility.ParseQueryString(query).Get("fileId");
                if (!string.IsNullOrEmpty(fileId))
                    Settings.FileId = Guid.Parse(fileId);

                string? phase = HttpUtility.ParseQueryString(query).Get("phase");
                if (!string.IsNullOrEmpty(phase))
                    SetPhase(phase);

            }

            private void SetPhase(string phase)
            {
                try
                {
                    Settings.Phase = (Phase)Enum.Parse(typeof(Phase), phase);
                }
                catch { }

            }
            private void SetGameMode(string v)
            {
                switch (v.ToLower())
                {
                    case "panel":
                        Settings.Mode = GameMode.AdminPanel;
                        break;
                    case "ungred":
                        Settings.Mode = GameMode.UngredObserver;
                        break;
                    case "signin":
                        Settings.Mode = GameMode.SignIn;
                        break;
                    default:
                        break;
                }
            }
            private void SetVtdPages(string v)
            {
                Settings.VtdPages.Clear();
                Settings.VtdPages.AddRange(
                    v.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .Select(x => new { Success = int.TryParse(x, out var i), Value = i })
                    .Where(x => x.Success)
                    .Select(x => x.Value)
                    );
            }
            private void SetAuthAndDbServer(string v)
            {
                if (!string.IsNullOrEmpty(v))
                {
                    var re = new Regex(@"^(?<server>.+?):(?<port>\d+)$");
                    var m = re.Match(v);
                    if (m.Success)
                    {
                        Settings.ConnectInfo.Address = m.Groups["server"].Value;
                        SetAuthAndDbPort(m.Groups["port"].Value);
                        return;
                    }
                }
                Settings.ConnectInfo.Address = v;
            }
            private void SetAuthAndDbPort(string v)
            {
                Settings.ConnectInfo.Port = int.Parse(v);
            }


            public void Option(string key, string value)
            {
                if (null != key && _keys.TryGetValue(key, out var action))
                    action.Invoke(value);
            }
            public void Key(string key) { }


            public void Path(string path)
            {
                var fullPath = System.IO.Path.GetFullPath(path);
                Settings.FilePath = fullPath;
            }
            public void Unknown(string arg) { }

            private void SetDebugMode(string value)
            {
                Settings.IsDebug = bool.Parse(value);
            }

        }
    }



}
