using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Imsat.Game.DTO;

namespace Imsat.Game.WpfPresentation.ViewModel.Reports.Summary
{
    public class ReportSummaryVM : ViewModelBase
    {
        public ObservableCollection<SummaryRowVM> Summary { get; } = new ObservableCollection<SummaryRowVM>();

        private double progressMaxWidth = 250;
        private readonly SummaryRowVM.Factory _summaryRowFactory;

        public ReportSummaryVM(SummaryRowVM.Factory summaryRowFactory)
        {
            _summaryRowFactory = summaryRowFactory;
        }
        public void SetData(IEnumerable<MemberReportDto> members)
        {
            var cashSummary = Summary.ToList();
            Summary.Clear();

            foreach (MemberReportDto member in members)
            {
                if (cashSummary.Any(x => x.Member == member.MemberName))
                {
                    var existMember = cashSummary.First(x => x.Member == member.MemberName);
                    SetMemberValues(member, existMember);
                }
                else
                {
                    var newMemberVm = _summaryRowFactory.Create();
                    newMemberVm.Member = member.MemberName;
                    SetMemberValues(member, newMemberVm);
                    cashSummary.Add(newMemberVm);
                }
            }
            SetProgressWidth(cashSummary);
            cashSummary = cashSummary.OrderByDescending(x => x.Sum.Value).ToList();

            //чтобы отсеить исключенные команды  
            var cash = new List<MemberReportDto>(members);
            foreach (var memberRow in cashSummary)
            {
                var existing = cash.FirstOrDefault(x => x.MemberName == memberRow.Member);
                if (existing != null)
                {
                    Summary.Add(memberRow);
                    cash.Remove(existing);
                }                  
            }
        }

        private void SetProgressWidth(IEnumerable<SummaryRowVM> summary)
        {
            if (summary is null || !summary.Any())
                return;
            var biggestValue = summary.Select(x => x.Sum.Value).Max();
            foreach (var member in summary)
            {
                member.Width = member.Sum.Value * progressMaxWidth / biggestValue;
            }
        }

        private void SetMemberValues(MemberReportDto member, SummaryRowVM existMember)
        {
            existMember.Arrivings.Value = GetParamValueOfMember(member, ParameterType.CountArriving);
            existMember.Departures.Value = GetParamValueOfMember(member, ParameterType.CountDeparture);
            existMember.Sum.Value = existMember.Arrivings.Value + existMember.Departures.Value;
        }

        private int GetParamValueOfMember(MemberReportDto member, ParameterType type)
        {
            return member.StationReports.Select(x => x.ParamReport)
                .Where(x => x.GetCalculatedParameter(type) != null)
                .Select(x => Convert.ToInt32(x.GetCalculatedParameter(type).Value))
                .Sum();
        }
    }
}
