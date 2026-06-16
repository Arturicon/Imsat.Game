using System;
using System.ComponentModel;
using System.Text.Json.Serialization;
using Imsat.Game.DTO.Types;

namespace Imsat.Game.DTO.DTos
{
    public class GamePlayStatus
    {
        public static GamePlayStatus None { get; } = new GamePlayStatus { State = GamePlayState.None };
        public static GamePlayStatus CreatePlaying(DateTime startAtUtc, TimeSpan duration, TimeSpan elapsed) => new GamePlayStatus
        {
            State = GamePlayState.Play,
            BeginUtc = startAtUtc,
            Duration = duration,
            Elapsed = elapsed,
            Countdown = duration - elapsed
        };
        public static GamePlayStatus CreatePaused(DateTime startAtUtc, DateTime pausedAtUtc, TimeSpan duration, TimeSpan elapsed) => new GamePlayStatus
        {
            State = GamePlayState.Pause,
            BeginUtc = startAtUtc,
            EndUtc = pausedAtUtc,
            Duration = duration,
            Elapsed = elapsed,
            Countdown = duration - elapsed
        };
        public static GamePlayStatus CreateCompleted(DateTime startAtUtc, DateTime completedAtUtc, TimeSpan duration, TimeSpan realDuration) => new GamePlayStatus
        {
            State = GamePlayState.Completed,
            BeginUtc = startAtUtc,
            EndUtc = completedAtUtc,
            Duration = duration,
            Elapsed = realDuration,
        };

        [DefaultValue(GamePlayState.None)]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public GamePlayState State { get; set; } = GamePlayState.None;        
        public TimeSpan? Countdown { get; set; }
        public TimeSpan? Elapsed { get; set; }
        public TimeSpan? Duration { get; set; }
        public DateTime? BeginUtc { get; set; }
        public DateTime? EndUtc { get; set; }
    }   
}
