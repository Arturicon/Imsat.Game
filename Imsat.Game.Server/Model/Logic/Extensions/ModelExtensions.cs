using Imsat.Formats;
using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.Model.AnalizeLogic.CheckMistakes;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters;
using Imsat.Game.Model.AnalizeLogic.Ranking;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Entities.Trains;
using Imsat.Game.Model.Settings;
using System;
using System.Linq;


namespace Imsat.Game.Model.Extensions
{
    public static class ModelExtensions
    {
        public static MemberReportDto ToMemberReportDto(this MemberReport memberReport)
        {
            return new MemberReportDto
            {
                MemberName = memberReport.MemberName,
                PageIndex = memberReport.PageIndex,
                DocPath = memberReport.DocPath,
                DefectiveOperations = memberReport.DefectiveOperations.Select(x => x.ToOperationDto()).ToList(),
                StationReports = memberReport.StationReports.Select(x => x.ToStationReportDto()).ToList(),
                RankingReport = memberReport.RankingReport.ToRankingReportDto()
            };
        }

        public static StationReportDto ToStationReportDto(this StationReport stationReport)
        {
            var parameters = stationReport.ParamReport.Parameters
                .Select(x => x.ToCalculatedParamDto());

            return new StationReportDto
            {
                StationName = stationReport.StationName,
                UnknownOperation = stationReport.UnknownOperation.Select(x => x.ToOperationDto()).ToList(),
                MistakeReport = stationReport.MistakeReport.ToMistakeReportDto(),
                ParamReport = new ParamReportDto
                {
                    Parameters = parameters.ToList(),                    
                },
                RankingReport = stationReport.RankingReport.ToRankingReportDto()
            };
        }


        public static RankingReportDto ToRankingReportDto(this RankingReport rankingReport)
        {
            return new RankingReportDto
            {
                MemberName = rankingReport.MemberName,
                Score = rankingReport.Score,
                Details = rankingReport.Details.Select(x => new RankAspectDto { Score = x.Score, Name = x.Name }).ToList()
            };
        }

        public static CalculatedParamDto ToCalculatedParamDto(this ICalculatedParameter calculatedParameter)
        {
            return new CalculatedParamDto
            {
                Measure = calculatedParameter.Measure,
                ParameterType = calculatedParameter.Type,
                Title = calculatedParameter.Title,
                Value = calculatedParameter.Value,
                ParameterGroup = calculatedParameter.Group,
            };
        }

        public static MistakeReportDto ToMistakeReportDto(this MistakeReport mistakeReport)
        {
            return new MistakeReportDto
            {
                StationName = mistakeReport.StationName,
                DocPath = mistakeReport.DocPath,
                MemberName = mistakeReport.MemberName,
                PageIndex = mistakeReport.PageIndex,
                AllTrains = mistakeReport.AllTrains.Select(x => x.ToTrainDto()).ToList(),
                OtherMistakes = mistakeReport.OtherMistakes.Select(x => x.ToMistakeDto()).ToList(),
                OperationsWithMistake = mistakeReport.OperationsWithMistake.Select(x => x.ToMistakeContainerDto()).ToList()
            };
        }

        public static MistakeContainerDto ToMistakeContainerDto(this IMistakeContainer container)
        {
            return new MistakeContainerDto
            {
                Name = container.Name,
                Mistakes = container.Mistakes.Select(x => x.ToMistakeDto()).ToList()
            };
        }

        public static TrainDto ToTrainDto(this ITrain train)
        {
            var dto = new TrainDto
            {
                Name = train.Name,
                Number = train.Number,
                EndTime = train.EndTime,
                IsCorrect = train.IsCorrect,
                RailwayTrack = train.RailwayTrack,
                StartTime = train.StartTime,
                TrainType = train.TrainType,
                IsStructureCorrectness = train.IsStructureCorrectness,
                Operations = train.Select(x => x.ToOperationDto()).ToList(),
                Mistakes = train.Mistakes.Select(x => x.ToMistakeDto()).ToList()
            };
            var locoT = train.GetType().GetProperty("LocomotiveTechService");
            if (locoT != null && locoT.GetValue(train) != null)
                dto.LocomotiveTechService = (locoT.GetValue(train) as IOperation).ToOperationDto();

            var locoC = train.GetType().GetProperty("LocomotiveCrew");
            if (locoC != null && locoC.GetValue(train) != null)
                dto.LocomotiveCrew = (locoC.GetValue(train) as IOperation).ToOperationDto();

            var chang = train.GetType().GetProperty("ChangingCrew");
            if (chang != null && chang.GetValue(train) != null)
                dto.ChangingCrew = (chang.GetValue(train) as IOperation).ToOperationDto();

            return dto;
        }

        public static OperationDto ToOperationDto(this IOperation operation)
        {
            var dto = new OperationDto
            {
                Name = operation.Name,
                Id = operation.Id,
                IsCorrectness = operation.IsCorrectness,
                StartTime = operation.StartTime,
                EndTime = operation.EndTime,
                Duration = operation.Duration,
                RailwayTrack = operation.RailwayTrack,
                Applicability = operation.Applicability,
                OperationType = operation.Type,
                Mistakes = operation.Mistakes.Select(x => x.ToMistakeDto()).ToList()
            };

            dto.ScheduleTime = operation.GetType().GetProperty("ScheduleTime") != null ? (operation as dynamic).ScheduleTime : default(TimeSpan);
            dto.Station = operation.GetType().GetProperty("Station") != null ? (operation as dynamic).Station : default(string);
            dto.Active = operation.GetType().GetProperty("Active") != null ? (operation as dynamic).Active : default(bool);
            dto.TrainNumber = operation.GetType().GetProperty("TrainNumber") != null ? (operation as dynamic).TrainNumber : default(string);
            return dto;
        }

        public static MistakeDto ToMistakeDto(this IMistake mistake)
        {
            return new MistakeDto
            {
                Subject = mistake.Subject,
                Description = mistake.Description,
                Ids = mistake.Ids.ToList(),
                MistakeGroup = mistake.MistakeGroup,
                MistakeType = mistake.MistakeType,
            };
        }
        public static MemberPackDto ToMemberPackDto(this Member member, Phase phase)
        {
            return new MemberPackDto
            {
                Name = member.Name,
                Id = member.Id,
                LastChange = member.LastChange,
                CurrentPhaseSettings = member.Settings[phase].Select(x => x.ToStationSettingsDto()).ToList()
            };
        }

        //public static BuildDataDto ToBuildData(this BuildData buildData) 
        //{

        //}

        public static StationSettingsDto ToStationSettingsDto(this StationSettings stationSettings)
        {
            return new StationSettingsDto
            {
                StationName = stationSettings.StationName,
                InitialData = stationSettings.InitialData.ToInitialDataDto(),
                SchemeData = stationSettings.SchemeData.ToSchemeDataDto()
            };
        }

        public static SchemeDataDto ToSchemeDataDto(this SchemeData schemeData)
        {
            return new SchemeDataDto
            {
                Id = schemeData.Id,
                Begin = schemeData.Begin,
                LocomotiveCrew = schemeData.LocomotiveCrew,
                StationName = schemeData.StationName,
                TimeLineDuration = schemeData.TimeLineDuration,
                WorkShift = schemeData.WorkShift
            };
        }

        public static InitialDataDto ToInitialDataDto(this InitialData initData)
        {
            var initDataDto = new InitialDataDto {Member = initData.Member, Station = initData.Station, StationType = initData.StationType };
            foreach (var element in initData.ArrivalMarks)
            {
                initDataDto.ArrivalMarks.Add(element.ToAdjustTrainMarkDto());
            }
            foreach (var element in initData.DepartureMarks)
            {
                initDataDto.DepartureMarks.Add(element.ToAdjustTrainMarkDto());
            }
            foreach (var element in initData.OperationDuration)
            {
                initDataDto.OperationDuration.Add(element.Key, new AdjustParamDto
                {
                    Title = element.Value.Title,
                    Value = element.Value.Value,
                    Measurement = element.Value.Measurement
                });
            }
            return initDataDto;
        }

        public static AdjustTrainMarkDto ToAdjustTrainMarkDto(this AdjustTrainMark adjustTrain)
        {
            return new AdjustTrainMarkDto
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
