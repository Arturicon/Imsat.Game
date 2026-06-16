using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using Imsat.Game.DTO;
using Imsat.Game.WpfPresentation.Services;
using Imsat.Game.WpfPresentation.Services.Interfaces;
using Imsat.Services;
using Imsat.Services.Dialog;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Imsat.Game.WpfPresentation.ViewModel.Settings
{
    public class MembersSettingsVM : ViewModelBase, IInitNotifyService
    {
        private IPopupNotifyService _notifyService;
        public ObservableCollection<MemeberInitialDataVM> MemberInitDataVMs { get; } = new ObservableCollection<MemeberInitialDataVM>();
        private MemeberInitialDataVM _selectedMemberData;
        private readonly GameHttpService _gameService;

        public MembersSettingsVM(GameHttpService gameService)
        {
            CmdResetAll = new RelayCommand(ResetAllHandler);
            CmdReset = new RelayCommand(ResetHandler);
            CmdUnloadSettings = new RelayCommand(UnloadSettingHandler);
            CmdSaveSettings = new RelayCommand(SaveSettingsHandler);
            CmdLoadSettings = new RelayCommand(LoadSettingsHandler);
            CmdSettingUseForAll = new RelayCommand(UseSettingForAllHandler);
            _gameService = gameService;
        }

        public MemeberInitialDataVM SelectedData
        {
            get => _selectedMemberData;
            set
            {
                _selectedMemberData = value;
                RaisePropertyChanged();
            }
        }
        public ICommand CmdResetAll { get; set; }
        public ICommand CmdReset { get; set; }
        public ICommand CmdSaveSettings { get; set; }
        public ICommand CmdUnloadSettings { get; set; }
        public ICommand CmdLoadSettings { get; set; }
        public ICommand CmdSettingUseForAll { get; set; }

        public void Init(IPopupNotifyService notifyService)
        {
            _notifyService = notifyService;
        }

        public async Task BuildInitData()
        {
            await App.Current.Dispatcher.Invoke(async () =>
            {
                MemberInitDataVMs.Clear();
                var apiMembers = await _gameService.GetMembers(App.GameSessionId.Value);
                IEnumerable<MemberPackDto> members;
                if (apiMembers.IsSuccess)
                    members = apiMembers.Value;
                else
                {
                    members = new List<MemberPackDto>();
                    await MessageService.ShowError(apiMembers.ErrorMessage);
                }
                foreach (var member in members)
                {
                    MemberInitDataVMs.Add(new MemeberInitialDataVM(member.CurrentPhaseSettings.Select(x => x.InitialData), member.Name));
                }
                if (members.Any())
                {
                    _selectedMemberData = MemberInitDataVMs.First();
                    RaisePropertyChanged(nameof(SelectedData));
                }
                foreach (var member in MemberInitDataVMs)
                    member.SaveBackup();
            });
        }
        private async void SaveSettingsHandler() 
        {
            foreach(var member in MemberInitDataVMs)
            {
                foreach(var station in member.InitialDataVMs)
                {
                    for (int i = 0; i<station.Arrivales.Count; i++)
                    {
                        station.InitData.ArrivalMarks[i].TrainType = station.Arrivales[i].TrainType;
                        station.InitData.ArrivalMarks[i].Time = station.Arrivales[i].Time;
                        station.InitData.ArrivalMarks[i].LoadingTrackOne = station.Arrivales[i].LoadingTrackOne;
                        station.InitData.ArrivalMarks[i].LoadingTrackTwo = station.Arrivales[i].LoadingTrackTwo;
                    }
                    for (int i = 0; i < station.Departures.Count; i++)
                    {
                        station.InitData.DepartureMarks[i].TrainType = station.Departures[i].TrainType;
                        station.InitData.DepartureMarks[i].Time = station.Departures[i].Time;
                        station.InitData.DepartureMarks[i].LoadingTrackOne = station.Departures[i].LoadingTrackOne;
                        station.InitData.DepartureMarks[i].LoadingTrackTwo = station.Departures[i].LoadingTrackTwo;
                    }
                    foreach(var operaion in station.Operations)
                    {
                        station.InitData.OperationDuration[operaion.Type].Value = operaion.Value;
                    }
                }
            }
            var settingResult = await _gameService.SaveMemberSettings(MemberInitDataVMs.Select(x => x.InitialDataVMs).SelectMany(y => y.Select(i => i.InitData)), App.GameSessionId.Value);
            if(settingResult)
                await _notifyService?.ShowNotification("Сохранено", TimeSpan.FromSeconds(1.5));
            else
                await _notifyService?.ShowNotification("Ошибка при сохранении", TimeSpan.FromSeconds(1.5));
        }
        private async void UseSettingForAllHandler()
        {
            foreach(var member in MemberInitDataVMs)
            {
                if (member.MemberName == SelectedData.MemberName)
                    continue;

                for(var i = 0; i < member.InitialDataVMs.Count; i++)
                {
                    member.InitialDataVMs[i].Copy(SelectedData.InitialDataVMs[i]);
                }
            }
            await _notifyService?.ShowNotification("Выбранные исходные данные применены ко всем командам", TimeSpan.FromSeconds(1.5));
        }
        private async void ResetAllHandler()
        {
            foreach (var settings in MemberInitDataVMs)
            {
                settings.Reset();
            }
            await _notifyService?.ShowNotification("Сброс всех исходных данных завершен", TimeSpan.FromSeconds(1.5));
        }
        private async void ResetHandler()
        {
            if (_selectedMemberData == null)
                return;
            _selectedMemberData.Reset();
            var settingResult = await _gameService.SaveMemberSettings(MemberInitDataVMs.Select(x => x.InitialDataVMs).SelectMany(y => y.Select(i => i.InitData)), App.GameSessionId.Value);
            await _notifyService?.ShowNotification("Сброс данных завершен", TimeSpan.FromSeconds(1.5));
        }

        private async void UnloadSettingHandler()
        {
            var request = new SaveFileDialogRequest();
            request.Filter = "Json files (*.json)|*.json";
            request.RestoreDirectory = true;
            request.FilterIndex = 0;
            request.DefaultFileName = "settings";
            var result = DialogService.SaveFile(request).Result;
            if (!result)
                return;

            var helper = new SaveHelper();
            var apiJsonString = await _gameService.UnloadSettings(App.GameSessionId.Value);
            if (apiJsonString.IsSuccess)
                await helper.SaveAsync(apiJsonString.Value, result.FileName);
            else
            {
                await MessageService.ShowError(apiJsonString.ErrorMessage);
            }
        }
        private async void LoadSettingsHandler()
        {
            var result = DialogService.OpenFile(filter: "Json files (*.json)|*.json", filterIndex: 0).Result;
            if (!result)
                return;
            var helper = new SaveHelper();
            var jsonString = helper.Load(result.FileName);
            await _gameService.LoadSettings(jsonString, App.GameSessionId.Value); //todo почему бы не делать это на клиенте
            BuildInitData(); //чтобы все онлайн менялось
        }
    }
}
