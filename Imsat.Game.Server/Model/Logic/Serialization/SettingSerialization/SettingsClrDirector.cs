using Imsat.Game.DTO;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Extensions;
using System.Collections.Generic;


namespace Imsat.Game.Model.Serialization
{
    internal class SettingsClrDirector
    {
        private readonly List<MemberInitDataDto> _settingsDto = new List<MemberInitDataDto>();
        public SettingsClrDirector(IEnumerable<Member> memberPacks)
        {
            foreach (var member in memberPacks)
            {
                var memberInitData = new MemberInitDataDto { Member = member.Name };
                foreach (var setting in member.Settings)
                {
                    memberInitData.Data[setting.Key] = new List<InitialDataDto>();
                    foreach (var station in setting.Value)
                    {
                        var initData = station.InitialData.ToInitialDataDto();
                        memberInitData.Data[setting.Key].Add(initData);
                    }                   
                }
                _settingsDto.Add(memberInitData);
            }

        }

        public void Build(IBuilder<MemberInitDataDto> builder)
        {
            builder.Build(_settingsDto);
        }
    }
}
