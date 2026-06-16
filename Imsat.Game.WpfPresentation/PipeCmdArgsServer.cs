using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
using System.Windows;

namespace Imsat.Game.WpfPresentation
{

    internal class PipeCmdArgsServer
    {
        private readonly Func<Dispatcher> _getDispatcher;
        public string PipeName { get; }

        public PipeCmdArgsServer(string pipeName, Func<Dispatcher> getDispatcher)
        {
            PipeName = pipeName;
            _getDispatcher = getDispatcher;
        }
        public bool TryRedirectToPipe(string[] args)
        {
            try
            {
                var client = new NamedPipeClientStream(PipeName);
                client.Connect(200);
                using StreamReader reader = new StreamReader(client);
                using StreamWriter writer = new StreamWriter(client);

                foreach (var arg in args)
                    writer.WriteLine(arg);
                return true;
            }
            catch { return false; }
        }
        public void StartServer(Func<string[], Task> argsAction)
        {
            Task.Run(async () =>
            {
                var server = new NamedPipeServerStream(PipeName);
                server.WaitForConnection();
                //await MessageService.ShowMessage("connected");
                using StreamReader reader = new StreamReader(server);
                using StreamWriter writer = new StreamWriter(server);
                var args = new List<string>();

                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    if (line == null) break;
                    args.Add(line);
                }

                await _getDispatcher().InvokeAsync(async () => await argsAction(args.ToArray()));
            }).ContinueWith(x => new PipeCmdArgsServer(PipeName, _getDispatcher).StartServer(argsAction));
        }

    }

}
