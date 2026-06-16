using Imsat.Game.WpfPresentation.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Ungred;
using Imsat.Com.UngredForDummies;
using System.IO;
using log4net;

namespace Imsat.Game.WpfPresentation.UngredModule
{
    public class UngredController
    {
        private UngManager _ung;

        public event Action<UngredDocument> OnSave;
        public event Action<UngredDocument> OnClose;
        public bool isStarted =>_ung!= null;

        public void StartUngred(string docPath)
        {
             _ung = UngManager.Get(docPath, false);
        }

        public void StartUngred(Stream stream, string name)
        {
            _ung = UngManager.Get(stream, false, name: name);
        }


        public void ObserveUngred()
        {
            if (_ung is null) return;
            ((DocumentEventsDisp_Event)_ung.Application.ActiveDocument).OnSave += Save;
            ((DocumentEventsDisp_Event)_ung.Application.ActiveDocument).OnClose += Close;
        }
        void Save(UngredDocument document)
        {
            OnSave?.Invoke(document);
        }
        void Close(UngredDocument document)
        {
            OnClose?.Invoke(document);
        }
    }
}
