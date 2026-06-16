using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Imsat.Game.DTO;

namespace Imsat.Game.WpfPresentation.ViewModel.Reports
{
    public class ReportDetailMemberScoreVM : ViewModelBase
    {
        private string _memberName;
        public string MemberName
        {
            get { return _memberName; }
            set { _memberName = value; RaisePropertyChanged(); }
        }
        public ObservableCollection<RankAspectVM> RankAspectVMs { get; set; } = new ObservableCollection<RankAspectVM>();

        public ReportDetailMemberScoreVM(RankingReportDto rankingReport)
        {
            MemberName = rankingReport.MemberName;
            foreach (var aspect in rankingReport.Details)
            {
                RankAspectVMs.Add(new RankAspectVM { Aspect = aspect.Name, Value = aspect.Score.ToString("N2") });
            }
        }
    }

    public class RankAspectVM
    {
        public string Aspect { get; set; }
        public string Value { get; set; }
    }
}
