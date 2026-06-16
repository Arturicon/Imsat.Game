using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using Imsat.Game.DTO;

namespace Imsat.Game.WpfPresentation.ViewModel.Settings
{
    public class MemeberInitialDataVM : ViewModelBase
    {
        public string MemberName { get; set; }
        public ObservableCollection<InitialDataVM> InitialDataVMs { get; } = new ObservableCollection<InitialDataVM>();

        private InitialDataVM _selected;
        public InitialDataVM Selected
        {
            get { return _selected; }
            set { _selected = value; RaisePropertyChanged(); }
        }
        public MemeberInitialDataVM(IEnumerable<InitialDataDto> initialDatas, string memberName)
        {
            MemberName = memberName;
            foreach (var stationInitData in initialDatas)
                InitialDataVMs.Add(new InitialDataVM(stationInitData));

            if (InitialDataVMs.Any())
                Selected = InitialDataVMs.First();
        }

        public void SaveBackup()
        {
            foreach (var stationData in InitialDataVMs)
                stationData.SaveBackup();
        }
        public void Reset()
        {
            foreach(var stationData in InitialDataVMs)
                stationData.ResetHandler();
        }
    }
}
