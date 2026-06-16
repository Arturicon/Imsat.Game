using GalaSoft.MvvmLight;
using Imsat.Collections.Generic;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using Imsat.Services.Dialog;
using Imsat.Services;
using GalaSoft.MvvmLight.Command;
using Imsat.Game.WpfPresentation.Services;
using Imsat.Game.WpfPresentation.Services.Interfaces;
using Imsat.Game.DTO;
using Imsat.Game.WpfPresentation.Settings;

namespace Imsat.Game.WpfPresentation.ViewModel.Reports
{
    public class ReportRankingVM : ViewModelBase
    {
        public ICommand CmdRankingUnloadWord { get; set; }
        public ObservableCollection<MemberRankVM> MemberRanking { get; } = new ObservableCollection<MemberRankVM>();
        public ObservableCollection<ReportDetailMemberScoreVM> ScoreDetails { get; set; } = new ObservableCollection<ReportDetailMemberScoreVM>();

        public MemberRankVM _selectedScoreDetail;
        private readonly GameHttpService _gameService;
        private readonly SystemSettings _systemSettings;

        public ReportRankingVM(GameHttpService gameService, SystemSettings systemSettings)
        {
            _gameService = gameService;
            _systemSettings = systemSettings;
            CmdRankingUnloadWord = new RelayCommand(UnloadRankingWordHandler);
        }

        public MemberRankVM SelectedScoreDetail
        {
            get { return _selectedScoreDetail; }
            set
            {
                _selectedScoreDetail = value;
                RaisePropertyChanged();
            }
        }
        public void AddMemberRank(IEnumerable<RankingReportDto> rankingReports)
        {
            MemberRanking.Clear();
            int num = 1;
            foreach (var report in rankingReports.OrderByDescending(x => x.Score))
            {
                var vm = new MemberRankVM
                {
                    Number = num.ToString(),
                    Member = report.MemberName,
                    Score = report.Score.ToString("N2"),
                    DetailReport = new ReportDetailMemberScoreVM(report)
                };
                MemberRanking.Add(vm);
                num++;
            }
        }

        private async void UnloadRankingWordHandler()
        {
            if (_selectedScoreDetail == null)
                return;
            var request = new SaveFileDialogRequest { Filter = "Document (.doc)|*.doc", DefaultFileName = $"{_selectedScoreDetail.Member}. Отчет по баллам" };
            var result = DialogService.SaveFile(request).Result;

            if (!result)
                return;

            //await _gameService.UnloadRankingReportAsWordAsync(result.FileName, _selectedScoreDetail.Member, App.GameId);
        }
    }
}
