using System;
using System.IO;
using System.Reflection;
using Microsoft.Win32;

namespace Imsat.Game.WpfPresentation.NewLogic
{
    class CustomPluggableUriProtocolHandler
    {
        public CustomPluggableUriProtocolHandler(string uriScheme, string command, string? applicationName = null)
        {
            CustomUriScheme = uriScheme;
            ApplicationName = applicationName;
            Command = command;
        }

        public bool Configure()
        {
            if (NeedToAddKeys()) 
            {
                AddRegKeys();
                return true;
            } 
            return false;
        }
        private string? ApplicationName { get; }
        private string CustomUriScheme { get; }
        private string Command { get; }

        string CustomUriSchemeKeyPath => RootKeyPath + @"\" + CustomUriScheme;
        string CustomUriSchemeKeyValueValue => $"URL:{CustomUriScheme}";
        string CommandKeyPath => CustomUriSchemeKeyPath + @"\shell\open\command";

        const string RootKeyPath = @"Software\Classes";

        const string CustomUriSchemeKeyValueName = "";
        const string UrlProtocolValueName = "URL Protocol";
        const string UrlProtocolValueValue = "";

        bool NeedToAddKeys()
        {
            var addKeys = false;

            using (var commandKey = Registry.CurrentUser.OpenSubKey(CommandKeyPath))
            {
                var commandValue = commandKey?.GetValue("");
                addKeys |= !Command.Equals(commandValue);
            }

            using (var customUriSchemeKey = Registry.CurrentUser.OpenSubKey(CustomUriSchemeKeyPath))
            {
                var uriValue = customUriSchemeKey?.GetValue(CustomUriSchemeKeyValueName);
                var protocolValue = customUriSchemeKey?.GetValue(UrlProtocolValueName);

                addKeys |= !CustomUriSchemeKeyValueValue.Equals(uriValue);
                addKeys |= !UrlProtocolValueValue.Equals(protocolValue);
            }

            return addKeys;
        }

        private RegistryKey OpenOrCreate(RegistryKey parent, string name)
        => parent.OpenSubKey(name, true) ?? parent.CreateSubKey(name, true);

        void AddRegKeys()
        {
            using (var classesKey = Registry.CurrentUser.OpenSubKey(RootKeyPath, true))
            {
                using (var root = OpenOrCreate(classesKey!, CustomUriScheme))
                {
                    root.SetValue("", $"URL:{CustomUriScheme}");
                    root.SetValue(UrlProtocolValueName, UrlProtocolValueValue);

                    using (var shell = OpenOrCreate(root, "shell"))
                    using (var open = OpenOrCreate(shell, "open"))
                    using (var command = OpenOrCreate(open, "command"))
                        command.SetValue("", Command);

                    if (null != ApplicationName)
                    {
                        using (var app = OpenOrCreate(root, "Application"))
                            app.SetValue("ApplicationName", ApplicationName);
                    }
                }
            }
        }
    }
}

