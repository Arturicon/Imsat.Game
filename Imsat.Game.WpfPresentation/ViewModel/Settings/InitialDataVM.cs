using GalaSoft.MvvmLight;
using System.Collections.ObjectModel;
using System.Windows.Input;
using GalaSoft.MvvmLight.Command;
using Imsat.Game.DTO;

namespace Imsat.Game.WpfPresentation.ViewModel.Settings
{
    public class InitialDataVM : ViewModelBase
    {
        public InitialDataDto InitData { get; private set; }
        public ObservableCollection<AdjustParamVM> Operations { get; } = new ObservableCollection<AdjustParamVM>();
        public ObservableCollection<AdjustTrainMarkVM> Arrivales { get; } = new ObservableCollection<AdjustTrainMarkVM>();
        public ObservableCollection<AdjustTrainMarkVM> Departures { get; } = new ObservableCollection<AdjustTrainMarkVM>();

        public string Station { get; }
        public StationType StationType { get; }
        public ICommand CmdReset { get; set; }


        private InitialDataDto _backup;
        public InitialDataVM(InitialDataDto initData)
        {
            StationType = initData.StationType;
            Station = initData.Station;
            CmdReset = new RelayCommand(ResetHandler);
            InitData = initData;
            SetData(initData);

            SaveBackup();
        }

        public void SaveBackup()
        {
            _backup = InitData.Clone();
        }

        public void Copy(InitialDataVM dataV)
        {
            Arrivales.Clear();
            Operations.Clear();
            Departures.Clear();

            foreach (var item in dataV.Arrivales)
            {
                Arrivales.Add(item.Clone());
            }
            foreach (var item in dataV.Departures)
            {
                Departures.Add(item.Clone());
            }
            foreach (var item in dataV.Operations)
            {
                Operations.Add(item.Clone());
            }
        }
        private void SetData(InitialDataDto initData)
        {
            Arrivales.Clear();
            Operations.Clear();
            Departures.Clear();

            foreach (var item in initData.ArrivalMarks)
            {
                Arrivales.Add(new AdjustTrainMarkVM(item));
            }
            foreach (var item in initData.DepartureMarks)
            {
                Departures.Add(new AdjustTrainMarkVM(item));
            }
            foreach (var item in initData.OperationDuration)
            {
                Operations.Add(new AdjustParamVM(item.Key, item.Value));
            }
        }

        public void ResetHandler()
        {
            InitData = _backup.Clone();
            SetData(InitData);
        }

    }
}
