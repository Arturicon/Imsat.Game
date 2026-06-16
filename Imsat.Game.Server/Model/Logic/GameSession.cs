using Imsat.Game.Model.Entities;
using System;
using System.Collections.Generic;
using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.DTO.DTos;
using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Video;
using System.Linq;
using System.Threading.Tasks;
using Imsat.Vtd.NodeJsNative.Stuff;

namespace Imsat.Game.Model
{
    public class GameSession
    {
        public GameSession(int id) 
        {
            Id = id;
            TimeStartUtc = DateTime.UtcNow;
        }
        public int Id { get; private set; }
        public CalculationResult Result { get; set; } = new CalculationResult();
        public List<Member> Members { get; set; } = new List<Member>();
        public UpdateTimer UpdateCalculationTimer { get; set; } = new UpdateTimer();
        public ObserverableTimer ServerGameTimer { get; set; }
        public GamePlayState GamePlayState { get; set; } = GamePlayState.None;

        public DateTime TimeStartUtc { get; set; }
        public SystemSettingsDto SystemSettings { get; set; } = new SystemSettingsDto();
        public TrainPatternsCatalog TrainPatternsCatalog { get; set; }

        private VideoMistakeManager VideoMistakeManager { get; set; }

        private readonly object _locker = new object();

        public CalculationResult GetCalculationResult()
        {
            lock (_locker)
            {
                return Result.Clone();
            }
        }
        public void ExecuteThreadSafe(Action action)
        {
            lock (_locker)
            {
                action?.Invoke();
            }
        }
        public void Start()
        {
            TrainPatternsCatalog = TrainPatternsCatalog.Instance.Clone();
            VideoMistakeManager = new VideoMistakeManager(SystemSettings);
            ServerGameTimer = new ObserverableTimer(TimeSpan.FromMinutes(SystemSettings.GameTime));
            ServerGameTimer.ElapsedEvent += () => GamePlayState = GamePlayState.Completed;
            ServerGameTimer.Reset();
            ServerGameTimer.Start();
            GamePlayState = GamePlayState.Play;
            UpdateCalculationTimer.SetUpdateTimer(true, SystemSettings.UpdateServerTime);
        }
        public void SetVideoMistake()
        {
            if (TryGetVideoMistakes(out IEnumerable<MistakePack> mistakes))
            {
                this.Result.MistakePacks = mistakes.ToList();
            }
        }
        private bool TryGetVideoMistakes(out IEnumerable<MistakePack> mistakes)
        {
            return VideoMistakeManager.TryGetMistakePacks(this.Result.MemberReports, out mistakes);
        }
    }
}
