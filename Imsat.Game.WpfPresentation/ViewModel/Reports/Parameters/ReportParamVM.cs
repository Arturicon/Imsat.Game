using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Dynamic;
using System.Linq;
using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;

namespace Imsat.Game.WpfPresentation.ViewModel.Reports
{
    public class ReportParamVM : ViewModelBase
    {
        public ObservableCollection<ParamStationResultVM> ParamResultVms { get; } = new ObservableCollection<ParamStationResultVM>();
        private ParamStationResultVM _selected;
        public ParamStationResultVM Selected
        {
            get { return _selected; }
            set { _selected = value; _selectedIndex = ParamResultVms.IndexOf(_selected); RaisePropertyChanged(); }
        }

        private bool _isMoreThenOne;
        private readonly ParamStationResultVM.Factory _paramStationResultFactory;
        private int _selectedIndex = -1;
        public ReportParamVM(ParamStationResultVM.Factory paramStationResultFactory)
        {
            _paramStationResultFactory = paramStationResultFactory;
        }

        public bool IsMoreThenOne
        {
            get { return _isMoreThenOne; }
            set { _isMoreThenOne = value; RaisePropertyChanged(); }
        }
        public void BuildParamTable(IEnumerable<MemberReportDto> reports, ParameterGroup parameterGroup)
        {
            var tempSelectedIndex = _selectedIndex;
            ParamResultVms.Clear();
            var stations = reports.SelectMany(x => x.StationReports).Select(x => x.StationName).Distinct();
            foreach (var station in stations)
            {
                var result = _paramStationResultFactory.Create(station);
                result.BuildParamTable(reports, parameterGroup);
                ParamResultVms.Add(result);
            }

            if (ParamResultVms.Any())
            {
                if (tempSelectedIndex != -1)
                    Selected = ParamResultVms[tempSelectedIndex];
                else
                    Selected = ParamResultVms.First();
            }
            IsMoreThenOne = ParamResultVms.Count() > 1;


        }
    }
}
