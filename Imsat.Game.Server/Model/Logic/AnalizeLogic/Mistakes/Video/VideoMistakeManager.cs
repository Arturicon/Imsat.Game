using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.AnalizeLogic.CheckMistakes;
using Imsat.Game.Model.Comparers;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Timers;

namespace Imsat.Game.Model.AnalizeLogic.Mistakes.Video
{
    public class VideoMistakeManager
    {
        private readonly TimerScript _timerScript;

        private bool _isCanBeShown = false;
        private readonly List<MistakeType> _mistakes = new List<MistakeType>
        {
            MistakeType.UncouplingWithoutAnchors, MistakeType.DepartureWithoutAnchors, MistakeType.BusyRailway, MistakeType.PlanUnperformed
        };
        private readonly SystemSettingsDto _systemSettingsDto;

        public VideoMistakeManager(SystemSettingsDto systemSettingsDto)
        {
            _timerScript = new TimerScript();
            _timerScript.ElapsedEvent += (s, e) =>
            {
                _isCanBeShown = true;
            };
            _timerScript.StartTimer(systemSettingsDto.VideoTimeOut * 60, false);
            _systemSettingsDto = systemSettingsDto;
        }

        
        public bool TryGetMistakePacks(IEnumerable<MemberReportDto> memberReports, out IEnumerable<MistakePack> mistakes)
        {
            mistakes = new List<MistakePack>();
            if (!_isCanBeShown)
                return false;

            _isCanBeShown = false;
            mistakes = FillMistakePackList(memberReports, _systemSettingsDto.CountOfVideo);
            _timerScript.StartTimer(_systemSettingsDto.VideoTimeOut * 60, false);
            return true;
        }

        private IEnumerable<MistakePack> FillMistakePackList(IEnumerable<MemberReportDto> memberReports, double countOfVideo)
        {
            var allMistakes = new List<MistakePack>();
            foreach (var report in memberReports)
            {
                var mReports = report.StationReports.Select(x => x.MistakeReport);
                foreach (var mistakeType in _mistakes)
                {
                    if (TryFindMistakes(mistakeType, mReports))
                    {
                        allMistakes.Add(new MistakePack { Member = report.MemberName, Mistake = mistakeType });
                    }
                }
            }
            var requiredAmountOfMistakes = TakeRequiredAmountOfMistakes(allMistakes, countOfVideo);
            return requiredAmountOfMistakes;
        }

        private IEnumerable<MistakePack> TakeRequiredAmountOfMistakes(IEnumerable<MistakePack> allMistakePacks, double countOfVideo)
        {
            if (!allMistakePacks.Any())
                return new List<MistakePack>();

            var result = new List<MistakePack>();
            var list = allMistakePacks.Distinct(new MistakePackComparer()).ToList();
            for (var i = 0; i < countOfVideo; i++)
            {
                if (!list.Any())
                    break;
                var index = new Random().Next(0, list.Count);
                result.Add(list[index]);
                list.RemoveAt(index);
            }
            return result;
        }
        private bool TryFindMistakes(MistakeType mistakeType, IEnumerable<MistakeReportDto> reports)
        {
            foreach (var train in reports.SelectMany(x => x.AllTrains))
            {
                if (train.Mistakes.Any(x => x.MistakeType == mistakeType))
                    return true;
            }
            foreach (var otherMistakes in reports.SelectMany(x => x.OtherMistakes))
            {
                if (otherMistakes.MistakeType == mistakeType)
                    return true;
            }
            return false;
        }
    }
}
