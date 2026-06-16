using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos.Settings;

namespace Imsat.Game.WpfPresentation.Settings
{
    public class SystemSettings
    {
        public ObservableValue<bool> UpdateTimerIsOn { get; } = new ObservableValue<bool>(true); //update calculation
        public ObservableValue<double> UpdateClientTime { get; } = new ObservableValue<double>(1); //update wpf view
        public ObservableValue<double> UpdateServerTime { get; } = new ObservableValue<double>(1); //update calculation
        public ObservableValue<int> HighlightTime { get; } = new ObservableValue<int>(4); //summaty table
        public ObservableValue<double> GameTime { get; } = new ObservableValue<double>(120);
        public ObservableValue<double> VideoTimeOut { get; } = new ObservableValue<double>(10); //the time-out between the possibility of showing videos
        public ObservableValue<int> CountOfVideo { get; } = new ObservableValue<int>(1); //the number of videos that can be shown at a time
        public ObservableValue<Round> CurrentRound { get; } = new ObservableValue<Round>();
        public ObservableValue<Phase> CurrentPhase { get; } = new ObservableValue<Phase>();

        public ObservableValue<int> LoceCrewEfficiencyStandard { get; set; } = new ObservableValue<int>(78); //78;
        public ObservableValue<int> DowntimeStandard { get; set; } = new ObservableValue<int>(247);// 247;
        public ObservableValue<int> DowntimeOfLocalTrainsStandard { get; set; } = new ObservableValue<int>(466);// 466;
        public ObservableValue<int> DowntimeOfUsualTrainsStandard { get; set; } = new ObservableValue<int>(126);// 126;
        public ObservableValue<int> CrewEfficiencyTPCStandard { get; set; } = new ObservableValue<int>(12);// 12;
        public ObservableValue<int> LoadingStandard { get; set; } = new ObservableValue<int>(350);// 350;
        public ObservableValue<int> UnloadingStandard { get; set; } = new ObservableValue<int>(350);// 350;

        public static SystemSettingsDto ToDto(SystemSettings systemSettings)
        {
            return new SystemSettingsDto
            {
                VideoTimeOut = systemSettings.VideoTimeOut.Value,
                CountOfVideo = systemSettings.CountOfVideo.Value,
                CurrentPhase = systemSettings.CurrentPhase.Value,
                CurrentRound = systemSettings.CurrentRound.Value,
                GameTime = systemSettings.GameTime.Value,
                HighlightTime = systemSettings.HighlightTime.Value,
                UpdateClientTime = systemSettings.UpdateClientTime.Value,
                UpdateServerTime = systemSettings.UpdateServerTime.Value,
                UpdateTimerIsOn = systemSettings.UpdateTimerIsOn.Value,
                ParamStandardSetting = new ParamStandardSettings
                {
                    CrewEfficiencyTPCStandard = systemSettings.CrewEfficiencyTPCStandard.Value,
                    DowntimeOfLocalTrainsStandard = systemSettings.DowntimeOfLocalTrainsStandard.Value,
                    DowntimeOfUsualTrainsStandard = systemSettings.DowntimeOfUsualTrainsStandard.Value,
                    DowntimeStandard = systemSettings.DowntimeStandard.Value,
                    LoadingStandard = systemSettings.LoadingStandard.Value, 
                    LoceCrewEfficiencyStandard = systemSettings.LoceCrewEfficiencyStandard.Value,
                    UnloadingStandard = systemSettings.UnloadingStandard.Value
                }
            };
        }
        
    }
}
