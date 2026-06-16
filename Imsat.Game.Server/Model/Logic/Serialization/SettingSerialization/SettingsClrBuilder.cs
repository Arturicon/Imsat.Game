using Imsat.Game.DTO;
using Imsat.Game.Model.Settings;
using System.Collections.Generic;

namespace Imsat.Game.Model.Serialization
{

    class SettingsClrBuilder : IBuilder<MemberInitDataDto>
    {
        public List<TempInitialDataPack> Settings { get; set; } = new List<TempInitialDataPack>();
        public void Build(IEnumerable<MemberInitDataDto> membersDto)
        {
            foreach (var memberDto in membersDto)
            {
                var tempMemberPack = new TempInitialDataPack();
                tempMemberPack.Member = memberDto.Member;

                foreach(var phaseData in memberDto.Data)
                {
                    tempMemberPack.InitialDatas[phaseData.Key] = new List<InitialData>();
                    foreach (var phaseSettingDto in phaseData.Value)
                    {
                        var initData = InitialData.Factory.CreateEmptyInitialData();
                        initData.Station = phaseSettingDto.Station;
                        initData.StationType = phaseSettingDto.StationType;
                        foreach (var elementDto in phaseSettingDto.ArrivalMarks)
                        {
                            initData.ArrivalMarks.Add(new AdjustTrainMark
                            {
                                Title = elementDto.Title,
                                Time = elementDto.Time,
                                TrainType = elementDto.TrainType,
                                LoadingTrackOne = elementDto.LoadingTrackOne,
                                LoadingTrackTwo = elementDto.LoadingTrackTwo
                            });
                        }
                        foreach (var elementDto in phaseSettingDto.DepartureMarks)
                        {
                            initData.DepartureMarks.Add(new AdjustTrainMark
                            {
                                Title = elementDto.Title,
                                Time = elementDto.Time,
                                TrainType = elementDto.TrainType,
                                LoadingTrackOne = elementDto.LoadingTrackOne,
                                LoadingTrackTwo = elementDto.LoadingTrackTwo
                            });
                        }
                        foreach (var element in phaseSettingDto.OperationDuration)
                        {
                            initData.OperationDuration[element.Key] = new AdjustParam(element.Value.Title, element.Value.Measurement, element.Value.Value);
                        }
                        tempMemberPack.InitialDatas[phaseData.Key].Add(initData);
                    }

                }
                Settings.Add(tempMemberPack);
            }
        }
    }

    class TempInitialDataPack
    {
        public string Member { get; set; }
        public Dictionary<Phase, List<InitialData>> InitialDatas { get; set; }= new Dictionary<Phase, List<InitialData>>();
    }
}
