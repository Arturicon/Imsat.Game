using Imsat.Game.WpfPresentation.Settings;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Imsat.Game.WpfPresentation.NewLogic
{
    class AppController
    {
        private readonly UngredModManager _ungredModManager;
        private readonly NewGameHttpService _gameHttpService;

        public AppController(UngredModManager ungredModManager, NewGameHttpService gameHttpService)
        {
            _ungredModManager = ungredModManager;
            _gameHttpService = gameHttpService;
        }



        public async Task OpenAndSubcribeToUngred()
        {
            var file = await _gameHttpService.GetFile();
            if (!file.IsSuccess)
                throw new System.Exception(file.ErrorMessage);
            await _ungredModManager.OpenSchemeFromServer(file.Value.Stream, file.Value.Name);
            _ungredModManager.SubscribeOnUngred();
        }

        private static object _lock = new();
        public static void WriteArgs(string[] args)
        {
            if (args == null || args.Length == 0) return;
            lock (_lock)
            {
                try
                {
                    var path = "D:\\Downloads\\args.txt";
                    File.Delete(path);
                    File.AppendAllText(path, args.Aggregate((x,y)=>$"{x} {y}"));
                }
                catch
                {
                }
            }
        }
    }
}
