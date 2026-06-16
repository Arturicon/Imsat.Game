using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.WpfPresentation.Settings;
using Imsat.ServicesImpl.InteractionMahapps;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace Imsat.Game.WpfPresentation.ViewModel
{
    [DataContract]
    public class AppSettingsViewModel : AppSettingsViewModelBase<AppSettingsViewModel>
    {
        #region ConfigLocation
        protected override string GetCompanyName()
        {
            return "IMSAT";
        }
        protected override string GetAppName()
        {
            return null;
        }
        protected override string GetLocalFileNameWithoutExtension()
        {
            return "CZTGame";
        }
        protected override JsonSerializerSettings ProvideSettings()
        {
            return new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.None,
                Formatting = Formatting.Indented,
            };
        }
        #endregion

        //[DataMember] private TrainPatternsCatalog Rules;
        [DataMember] private SystemSettingsDto SystemSettingsDto;

        public SystemSettings Settings { get; private set; } = new SystemSettings();
        public AppSettingsViewModel() : base()
        {
            var hz = GetSettingsFilePath();
        }

        [OnSerializing]
        private void OnSerializing(StreamingContext context)
        {
            //Rules = TrainPatternsCatalog.Instance;
            SystemSettingsDto = new SystemSettingsDto();
            SystemSettingsDto.VideoTimeOut = Settings.VideoTimeOut.Value;
            SystemSettingsDto.CountOfVideo = Settings.CountOfVideo.Value;
            SystemSettingsDto.CurrentPhase = Settings.CurrentPhase.Value;
            SystemSettingsDto.CurrentRound = Settings.CurrentRound.Value;
            SystemSettingsDto.GameTime = Settings.GameTime.Value;
            SystemSettingsDto.HighlightTime = Settings.HighlightTime.Value;
            SystemSettingsDto.UpdateClientTime = Settings.UpdateClientTime.Value;
            SystemSettingsDto.UpdateServerTime = Settings.UpdateServerTime.Value;
            SystemSettingsDto.UpdateTimerIsOn = Settings.UpdateTimerIsOn.Value;

            SystemSettingsDto.ParamStandardSetting.CrewEfficiencyTPCStandard = Settings.CrewEfficiencyTPCStandard.Value;
            SystemSettingsDto.ParamStandardSetting.LoadingStandard = Settings.LoadingStandard.Value;
            SystemSettingsDto.ParamStandardSetting.DowntimeOfLocalTrainsStandard = Settings.DowntimeOfLocalTrainsStandard.Value;
            SystemSettingsDto.ParamStandardSetting.DowntimeStandard = Settings.DowntimeStandard.Value;
            SystemSettingsDto.ParamStandardSetting.DowntimeOfUsualTrainsStandard = Settings.DowntimeOfUsualTrainsStandard.Value;
            SystemSettingsDto.ParamStandardSetting.UnloadingStandard = Settings.UnloadingStandard.Value;
            SystemSettingsDto.ParamStandardSetting.LoceCrewEfficiencyStandard = Settings.LoceCrewEfficiencyStandard.Value;

        }
        protected override void OnDeserialized(StreamingContext context)
        {
            base.OnDeserialized(context);

            //if (null != Rules)
            //{
            //    TrainPatternsCatalog.Initialize(Rules);
            //}

            if (SystemSettingsDto != null)
            {
                Settings.VideoTimeOut.Value = SystemSettingsDto.VideoTimeOut;
                Settings.CountOfVideo.Value = SystemSettingsDto.CountOfVideo;
                Settings.CurrentPhase.Value = SystemSettingsDto.CurrentPhase;
                Settings.CurrentRound.Value = SystemSettingsDto.CurrentRound;
                Settings.GameTime.Value = SystemSettingsDto.GameTime;
                Settings.HighlightTime.Value = SystemSettingsDto.HighlightTime;
                Settings.UpdateClientTime.Value = SystemSettingsDto.UpdateClientTime;
                Settings.UpdateServerTime.Value = SystemSettingsDto.UpdateServerTime;
                Settings.UpdateTimerIsOn.Value = SystemSettingsDto.UpdateTimerIsOn;

                Settings.CrewEfficiencyTPCStandard.Value =SystemSettingsDto.ParamStandardSetting.CrewEfficiencyTPCStandard;
                Settings.LoadingStandard.Value = SystemSettingsDto.ParamStandardSetting.LoadingStandard;
                Settings.DowntimeOfLocalTrainsStandard.Value=  SystemSettingsDto.ParamStandardSetting.DowntimeOfLocalTrainsStandard;
                Settings.DowntimeStandard.Value = SystemSettingsDto.ParamStandardSetting.DowntimeStandard;
                Settings.DowntimeOfUsualTrainsStandard.Value = SystemSettingsDto.ParamStandardSetting.DowntimeOfUsualTrainsStandard;
                Settings.UnloadingStandard.Value = SystemSettingsDto.ParamStandardSetting.UnloadingStandard;
                Settings.LoceCrewEfficiencyStandard.Value = SystemSettingsDto.ParamStandardSetting.LoceCrewEfficiencyStandard;
            }

        }

        public void DoSave()
        {
            if (IsDeserializing) return;
            Save();
        }
    }

}
