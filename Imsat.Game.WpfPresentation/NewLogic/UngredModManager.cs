using Imsat.Com.UngredForDummies;
using Imsat.Game.WpfPresentation.Services;
using Imsat.Game.WpfPresentation.Settings;
using Imsat.Game.WpfPresentation.UngredModule;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;
using Ungred;


namespace Imsat.Game.WpfPresentation.NewLogic
{
    class UngredModManager
    {
        private readonly NewGameHttpService _gameHttpService;
        private readonly CmdStartupSettings _startupSettings;
        private UngManager? _ungManager;

        public UngredModManager(NewGameHttpService gameHttpService, StartupSettings startupSettings)
        {
            _gameHttpService = gameHttpService;
            _startupSettings = startupSettings.Cmd;
        }

        public async Task OpenSchemeFromServer(Stream stream, string name)
        {
            _ungManager = UngManager.Get(stream, false, name: name);
        }


        public void SubscribeOnUngred()
        {
            if (_ungManager is null || _ungManager.Application is null) return;
            ((DocumentEventsDisp_Event)_ungManager.Application.ActiveDocument).OnBeforeSave += new DocumentEventsDisp_OnBeforeSaveEventHandler(UngredModManager_OnBeforeSave);
            ((DocumentEventsDisp_Event)_ungManager.Application.ActiveDocument).OnSave += SaveFileToServer;
            ((DocumentEventsDisp_Event)_ungManager.Application.ActiveDocument).OnBeforeClose += UngredModManager_OnBeforeClose;
        }

        private void UngredModManager_OnBeforeSave(UngredDocument sender, ref bool cancel)
        {            
            cancel = true;
        }

        private void UngredModManager_OnBeforeClose(UngredDocument sender, ref bool cancel)
        {
            if (_ungManager is null || _ungManager.Application is null) return;

            ((DocumentEventsDisp_Event)_ungManager.Application.ActiveDocument).OnSave -= SaveFileToServer;
            ((DocumentEventsDisp_Event)_ungManager.Application.ActiveDocument).OnBeforeClose -= UngredModManager_OnBeforeClose;
            App.Current.Shutdown();
        }

        private async void SaveFileToServer(UngredDocument uDoc)
        {
            var data = ReadFileToBytes(uDoc);
            using var ms = new MemoryStream(data);
            var result = await _gameHttpService.UpdateFile(ms, uDoc.Name);
        }

        private byte[] ReadFileToBytes(UngredDocument uDoc)
        {
            var memberName = Path.GetFileNameWithoutExtension(uDoc.Name);
            using var stream = uDoc.GetStream(OutputFormat.Xml);
            var data = new byte[stream.Length];
            stream.Read(data, 0, data.Length);
            return data;
        }
    }
}
