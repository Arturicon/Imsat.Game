using GalaSoft.MvvmLight;
using Imsat.Game.DTO;
using Imsat.Game.WpfPresentation.ViewModel.Entity;
using System.Collections.ObjectModel;
using System.Linq;


namespace Imsat.Game.WpfPresentation.ViewModel.Reports
{
    public class ReportDefectiveOperationsVM : ViewModelBase
    {
        public ObservableCollection<HighlightVM> Operations { get; set; } = new ObservableCollection<HighlightVM>();
        public HighlightVM AllDefectiveOperations { get; set; }

        private string _memberName;
        public string MemberName
        {
            get { return _memberName; }
            set { _memberName = value; RaisePropertyChanged(); }
        }
        public ReportDefectiveOperationsVM(MemberReportDto report) //todo
        {
            MemberName = report.MemberName;
            foreach (var operation in report.DefectiveOperations)
            {
                Operations.Add(new HighlightVM(report.DocPath, report.PageIndex, operation.Name, operation.Id));
            }
            if (report.DefectiveOperations.Any())
                AllDefectiveOperations = new HighlightVM(report.DocPath, report.PageIndex, "Выделить все", report.DefectiveOperations.Select(x => x.Id).ToArray());
        }
    }
}
