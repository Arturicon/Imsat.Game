using GalaSoft.MvvmLight;
using Imsat.Game.WpfPresentation.ViewModel.Entity;
using System.Collections.ObjectModel;
using System.Linq;
using Imsat.Game.DTO;

namespace Imsat.Game.WpfPresentation.ViewModel.Reports
{
    public class ReportStationMistakesVM : ViewModelBase
    {
        public ObservableCollection<WrongOperationVM> WrongOperations { get; } = new ObservableCollection<WrongOperationVM>();
        public ObservableCollection<TrainVM> Trains { get;} = new ObservableCollection<TrainVM>();
        public ObservableCollection<MistakeVM> Mistakes { get; } = new ObservableCollection<MistakeVM>();
        private string _stationName;
        public string StationName
        {
            get { return _stationName; }
            set { _stationName = value; RaisePropertyChanged(); }
        }
        
        public ReportStationMistakesVM(StationReportDto fieldReport)
        {
            _stationName = fieldReport.StationName;
            var report = fieldReport.MistakeReport;
            int number1 = 0;
            foreach (var train in report.AllTrains.OrderBy(x => !x.IsCorrect))
            {
                number1++;
                Trains.Add(new TrainVM(train, report.DocPath, report.PageIndex, number1));
            }

            int number2 = 0;
            foreach (var mistake in report.OperationsWithMistake)
            {
                number2++;
                WrongOperations.Add(new WrongOperationVM(mistake, report.DocPath, report.PageIndex, number2));
            }

            int number3 = 0;
            foreach(var mistake in report.OtherMistakes)
            {
                number3++;
                Mistakes.Add(new MistakeVM(mistake, report.DocPath, report.PageIndex, number3));
            }
        }
    }
}
