using Imsat.Game.DTO;
using Imsat.Game.Model.Settings;
using System;
using System.Collections.Generic;
using System.Text;

namespace Imsat.Game.Model.Extensions
{
    public static class DtoExtensions
    {
        public static InitialData ToInitialData(this InitialDataDto initDataDto, Phase phase)
        {
            var initData = InitialData.Factory.Create(initDataDto.Member, initDataDto.StationType, initDataDto.Station, phase);
            initData.SetNewData(initDataDto);
            return initData;
        }

        public static AdjustTrainMark ToAdjustTrainMark(this AdjustTrainMarkDto adjustTrain)
        {
            return new AdjustTrainMark
            {
                Title = adjustTrain.Title,
                Time = adjustTrain.Time,
                TrainType = adjustTrain.TrainType,
                LoadingTrackOne = adjustTrain.LoadingTrackOne,
                LoadingTrackTwo = adjustTrain.LoadingTrackTwo,
            };
        }
    }
}
