using GalaSoft.MvvmLight;
using System.Collections.ObjectModel;
using System.Linq;
using Imsat.Game.DTO;

namespace Imsat.Game.WpfPresentation.ViewModel.Reports
{
    public class ReportMemberMistakeVM : ViewModelBase
    {
        public ObservableCollection<ReportStationMistakesVM> StationMistakeReports { get; } = new ObservableCollection<ReportStationMistakesVM>();
        private ReportStationMistakesVM _selected;

        private string _memberName;

        public ReportStationMistakesVM Selected
        {
            get { return _selected; }
            set { _selected = value; RaisePropertyChanged(); }
        }
        public string MemberName
        {
            get { return _memberName; }
            set { _memberName = value; RaisePropertyChanged(); }
        }
        public MemberReportDto Report { get; }

        private bool _isMoreThenOne;
        public bool IsMoreThenOne
        {
            get { return _isMoreThenOne; }
            set { _isMoreThenOne = value; RaisePropertyChanged(); }
        }
        public ReportMemberMistakeVM(MemberReportDto memberReport)
        {
            Report = memberReport;
            MemberName = memberReport.MemberName;
            foreach (var stationReport in memberReport.StationReports)
                StationMistakeReports.Add(new ReportStationMistakesVM(stationReport));

            if (StationMistakeReports.Any())
                Selected = StationMistakeReports.First();
            IsMoreThenOne = StationMistakeReports.Count() > 1;
        }

        
    }
}
