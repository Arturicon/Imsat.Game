using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using Imsat.Services.Dialog;
using Imsat.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Formats;
using Imsat.Game.WpfPresentation.WordReports;
using System.Threading.Tasks;

namespace Imsat.Game.WpfPresentation.ViewModel.Reports
{
    public class ParamStationResultVM : ViewModelBase
    {
        private string _station;
        public string Station
        {
            get => _station;
            set { _station = value; RaisePropertyChanged(); }
        }

        public ICommand CmdWordUnload { get; set; }


        public ObservableCollection<Dictionary<string, object>> TableParamData { get; set; } = new ObservableCollection<Dictionary<string, object>>();
        private readonly string _format = "N1";

        public ParamStationResultVM(string station)
        {
            Station = station;
            CmdWordUnload = new RelayCommand(WordUnloadHandler);
        }
        public void BuildParamTable(IEnumerable<MemberReportDto> reports, ParameterGroup parameterGroup)
        {
            TableParamData.Clear();

            if (!reports.Any()) return;

            var listOfParams = reports.SelectMany(x => x.StationReports)
                .FirstOrDefault(x => x.StationName == Station).ParamReport.Parameters.Where(x => x.ParameterGroup == parameterGroup).ToList();
            for (var i = 0; i < listOfParams.Count; i++)
            {
                var row = new Dictionary<string, object>
                {
                    { "Номер", i },
                    { "Наименования показателей", listOfParams[i].Title },
                    { "Единица измерения", listOfParams[i].Measure }
                };
                foreach (var member in reports)
                {
                    var stationReport = member.StationReports.Where(x => x.StationName == Station).FirstOrDefault();
                    if (stationReport == null)
                        continue;
                    row.Add(member.MemberName, stationReport.ParamReport.Parameters.Where(x=>x.ParameterGroup==parameterGroup).ToList()[i].Value);
                }
                TableParamData.Add(row);
            }
        }

        private async void WordUnloadHandler()
        {
            var request = new SaveFileDialogRequest { Filter = "Document (.doc)|*.doc", DefaultFileName = $"Отчет по показателям" };
            var result = DialogService.SaveFile(request).Result;

            if (!result)
                return;

            await Task.Run(() =>
            {
                var config = new WordFormat.WordConfig { Visible = false, SavePath = result.FileName, CloseAfterDone = true, IsAlbum = true };
                var builder = new WordFormat.WordBuilder(config);
                var clrDirector = new ParamWordReport(TableParamData);
                clrDirector.Serialize(builder);
            });
        }

        public class Factory : DiFactory<ParamStationResultVM>
        {
            public Factory(IServiceProvider serviceProvider) : base(serviceProvider)
            {
            }
        }
    }
}
