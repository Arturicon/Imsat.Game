using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json.Serialization;

namespace Imsat.Game.Model.Settings
{
    //данные заполняемые пользователем
    public class InitialData
    {
        private Dictionary<OperationType, AdjustParam> _operationDuration = new Dictionary<OperationType, AdjustParam>();
        private List<AdjustTrainMark> _arrivalMarks = new List<AdjustTrainMark>();
        private List<AdjustTrainMark> _departureMarks = new List<AdjustTrainMark>();

        public List<AdjustTrainMark> ArrivalMarks => _arrivalMarks;
        public List<AdjustTrainMark> DepartureMarks => _departureMarks;
        public Dictionary<OperationType, AdjustParam> OperationDuration => _operationDuration;

        public string Station { get; set; }
        public string Member { get; }

        public StationType StationType { get; set; }

        private InitialData _backup;
        private InitialData(string member, StationType stationType, string station)
        {
            StationType = stationType;
            Member = member;
            Station = station;
        }
        private InitialData()
        {

        }

        private void Backup(InitialData backup)
        {
            _backup = backup;
        }
        public AdjustParam GetOperationSetting(OperationType type)
        {
            foreach (var item in _operationDuration)
            {
                if (item.Key == type)
                    return item.Value;
            }
            return null;
        }


        public void SetNewMarks(InitialData initData)
        {
            _arrivalMarks.Clear();
            _departureMarks.Clear();
            foreach (var item in initData._arrivalMarks)
            {
                _arrivalMarks.Add(item.Clone());
            }
            foreach (var item in initData._departureMarks)
            {
                _departureMarks.Add(item.Clone());
            }
        }
        public void SetNewData(InitialData initData)
        {
            SetNewMarks(initData);
            foreach (var item in initData._operationDuration)
            {
                if (_operationDuration.ContainsKey(item.Key))
                    _operationDuration[item.Key].Value = item.Value.Value;
            }
        }

        public void SetNewMarks(InitialDataDto initDataDto)
        {
            _arrivalMarks.Clear();
            _departureMarks.Clear();
            foreach (var item in initDataDto.ArrivalMarks)
            {
                _arrivalMarks.Add(item.ToAdjustTrainMark());
            }
            foreach (var item in initDataDto.DepartureMarks)
            {
                _departureMarks.Add(item.ToAdjustTrainMark());
            }
        }
        public void SetNewData(InitialDataDto initDataDto)
        {
            SetNewMarks(initDataDto);
            foreach (var item in initDataDto.OperationDuration)
            {
                if (_operationDuration.ContainsKey(item.Key))
                    _operationDuration[item.Key].Value = item.Value.Value;
            }
        }

        public void Reset()
        {
            SetNewData(_backup);
        }


        public class Factory
        {
            public static InitialData CreateEmptyInitialData()
            {
                return new InitialData();
            }
            public static InitialData Create(string member, StationType stationType, string stationName, Phase phase)
            {
                if (phase == Phase.First)
                {
                    return GetInitialDataFirstPhase_A(member, stationType, stationName);
                }
                else if (phase == Phase.Second)
                {
                    return GetInitialDataSecondPhase_A(member, stationType, stationName);
                }
                else if (phase == Phase.Third)
                {
                    if (stationName.Equals(StationName.A))
                        return GetInitialDataThirdPhase_A(member, stationType, stationName);
                    else if (stationName.Equals(StationName.B))
                        return GetInitialDataThirdPhase_B(member, stationType, stationName);
                    else if (stationName.Equals(StationName.V))
                        return GetInitialDataThirdPhase_V(member, stationType, stationName);
                }
                throw new NotImplementedException();

            }

            private static InitialData GetInitialDataSecondPhase_A(string member, StationType stationType, string station)
            {
                InitialData initData = CreateData();
                initData.Backup(CreateData());
                return initData;

                InitialData CreateData()
                {
                    return new InitialData(member, stationType, station)
                    {
                        _operationDuration = new Dictionary<OperationType, AdjustParam>
                        {
                            {OperationType.Fixation, new AdjustParam("Закрепление/снятие", "минут", 6) },
                            {OperationType.ReduceBrake, new AdjustParam("Сокращенное опробование тормозов", "минут", 14) },
                            {OperationType.TechService, new AdjustParam("Техническое обслуживание вагонов", "минут", 46) },
                            {OperationType.CommercialInspection, new AdjustParam("Коммерческий осмотр", "минут", 34)  },
                            {OperationType.AcceptanceAndDelivery, new AdjustParam("Приемо-сдаточные операции", "минут", 16) },
                            {OperationType.Unloading, new AdjustParam("Выгрузка", "минут", 120) },
                            {OperationType.Loading, new AdjustParam("Погрузка", "минут", 180) },
                        },
                        _arrivalMarks = new List<AdjustTrainMark>
                        {
                            {new AdjustTrainMark("2001", new TimeSpan(5,10,0))
                                { TrainType=TrainType.P2ShuntingTrain, LoadingTrackOne=RailwayTrack.Factory_1, LoadingTrackTwo=RailwayTrack.Factory_4}},
                            {new AdjustTrainMark("2003", new TimeSpan(5,20,0))
                                { TrainType=TrainType.P2ShuntingTrain, LoadingTrackOne=RailwayTrack.Factory_2, LoadingTrackTwo=RailwayTrack.Factory_3 }},
                            {new AdjustTrainMark("2005", new TimeSpan(5,30,0)) },
                            {new AdjustTrainMark("2007", new TimeSpan(6,30,0)) },
                            {new AdjustTrainMark("2009", new TimeSpan(6,40,0)) },
                            {new AdjustTrainMark("2011", new TimeSpan(7,0,0)) },
                            {new AdjustTrainMark("2013", new TimeSpan(8,20,0))
                                { TrainType=TrainType.P2ShuntingTrain, LoadingTrackOne=RailwayTrack.Factory_1, LoadingTrackTwo=RailwayTrack.Factory_4 }},
                            {new AdjustTrainMark("2015", new TimeSpan(8,30,0)) },
                            {new AdjustTrainMark("2017", new TimeSpan(8,50,0)) },
                            {new AdjustTrainMark("2019", new TimeSpan(9,0,0)) },
                            {new AdjustTrainMark("2021", new TimeSpan(9,30,0)) },
                            {new AdjustTrainMark("2023", new TimeSpan(10,30,0)) },
                            {new AdjustTrainMark("2025", new TimeSpan(10,40,0))
                                { TrainType=TrainType.P2ShuntingTrain, LoadingTrackOne=RailwayTrack.Factory_2, LoadingTrackTwo=RailwayTrack.Factory_3 }},
                            {new AdjustTrainMark("2027", new TimeSpan(10,50,0))
                                { TrainType=TrainType.P2ShuntingTrain, LoadingTrackOne=RailwayTrack.Factory_1, LoadingTrackTwo=RailwayTrack.Factory_4}},
                            {new AdjustTrainMark("2029", new TimeSpan(11,0,0)) },
                            {new AdjustTrainMark("2031", new TimeSpan(11,10,0)) },
                            {new AdjustTrainMark("2033", new TimeSpan(12,50,0))
                                {TrainType = TrainType.P2ShuntingTrain, LoadingTrackOne = RailwayTrack.Factory_2, LoadingTrackTwo = RailwayTrack.Factory_3}},
                            {new AdjustTrainMark("2035", new TimeSpan(13,50,0)) },
                            {new AdjustTrainMark("2037", new TimeSpan(14,40,0)) },
                            {new AdjustTrainMark("2039", new TimeSpan(15,0,0)) },
                            {new AdjustTrainMark("2041", new TimeSpan(16,10,0))
                                {TrainType = TrainType.P2ShuntingTrain, LoadingTrackOne = RailwayTrack.Factory_1, LoadingTrackTwo = RailwayTrack.Factory_4}},
                            {new AdjustTrainMark("2043", new TimeSpan(17,0,0))
                                {TrainType = TrainType.P2ShuntingTrain, LoadingTrackOne = RailwayTrack.Factory_2, LoadingTrackTwo = RailwayTrack.Factory_3}},
                            {new AdjustTrainMark("2045", new TimeSpan(17,30,0)) },
                            {new AdjustTrainMark("2047", new TimeSpan(18,10,0)) },
                            {new AdjustTrainMark("2049", new TimeSpan(19,0,0)) },
                            {new AdjustTrainMark("2051", new TimeSpan(20,10,0)) },
                            {new AdjustTrainMark("2053", new TimeSpan(21,0,0)) },
                            {new AdjustTrainMark("2055", new TimeSpan(22,0,0)) },
                        },
                        _departureMarks = new List<AdjustTrainMark>
                        {
                            {new AdjustTrainMark("2201", new TimeSpan(5,40,0)) },
                            {new AdjustTrainMark("2203", new TimeSpan(6,20,0)) },
                            {new AdjustTrainMark("2205", new TimeSpan(6,40,0)) },
                            {new AdjustTrainMark("2207", new TimeSpan(6,50,0)) },
                            {new AdjustTrainMark("2209", new TimeSpan(7,10,0)) },
                            {new AdjustTrainMark("2211", new TimeSpan(7,20,0)) },
                            {new AdjustTrainMark("2213", new TimeSpan(7,30,0)) },
                            {new AdjustTrainMark("2215", new TimeSpan(7,40,0)) },
                            {new AdjustTrainMark("2217", new TimeSpan(8,40,0)) },
                            {new AdjustTrainMark("2219", new TimeSpan(9,0,0)) },
                            {new AdjustTrainMark("2221", new TimeSpan(9,10,0)) },
                            {new AdjustTrainMark("3801", new TimeSpan(9,20,0)) },
                            {new AdjustTrainMark("2223", new TimeSpan(9,30,0)) },
                            {new AdjustTrainMark("2225", new TimeSpan(9,40,0)) },
                            {new AdjustTrainMark("2227", new TimeSpan(9,50,0)) },
                            {new AdjustTrainMark("2229", new TimeSpan(10,0,0)) },
                            {new AdjustTrainMark("2231", new TimeSpan(10,30,0)) },
                            {new AdjustTrainMark("2233", new TimeSpan(10,40,0)) },
                            {new AdjustTrainMark("2235", new TimeSpan(11,10,0)) },
                            {new AdjustTrainMark("2237", new TimeSpan(11,20,0)) },
                            {new AdjustTrainMark("2239", new TimeSpan(11,30,0)) },
                            {new AdjustTrainMark("2241", new TimeSpan(11,50,0)) },
                            {new AdjustTrainMark("2243", new TimeSpan(12,0,0)) },
                            {new AdjustTrainMark("2245", new TimeSpan(13,0,0)) },
                            {new AdjustTrainMark("2247", new TimeSpan(13,40,0)) },
                            {new AdjustTrainMark("2249", new TimeSpan(14,0,0)) },
                            {new AdjustTrainMark("2251", new TimeSpan(14,40,0)) },
                            {new AdjustTrainMark("2253", new TimeSpan(14,50,0)) },
                            {new AdjustTrainMark("2255", new TimeSpan(15,10,0)) },
                            {new AdjustTrainMark("3803", new TimeSpan(15,20,0)) },
                            {new AdjustTrainMark("2257", new TimeSpan(15,30,0)) },
                            {new AdjustTrainMark("2259", new TimeSpan(15,50,0)) },
                            {new AdjustTrainMark("3807", new TimeSpan(16,10,0)) },
                            {new AdjustTrainMark("2261", new TimeSpan(17,10,0)) },
                            {new AdjustTrainMark("2263", new TimeSpan(17,40,0)) },
                            {new AdjustTrainMark("2265", new TimeSpan(17,50,0)) },
                            {new AdjustTrainMark("2267", new TimeSpan(18,20,0)) },
                            {new AdjustTrainMark("2269", new TimeSpan(18,30,0)) },
                            {new AdjustTrainMark("2271", new TimeSpan(19,0,0)) },
                            {new AdjustTrainMark("2273", new TimeSpan(20,20,0)) },
                            {new AdjustTrainMark("2275", new TimeSpan(21,0,0)) },
                            {new AdjustTrainMark("2277", new TimeSpan(21,10,0)) },
                            {new AdjustTrainMark("3805", new TimeSpan(21,20,0)) },
                            {new AdjustTrainMark("2279", new TimeSpan(21,50,0)) },
                            {new AdjustTrainMark("2281", new TimeSpan(22,10,0)) },
                            {new AdjustTrainMark("2283", new TimeSpan(22,50,0)) },
                            {new AdjustTrainMark("2285", new TimeSpan(23,10,0)) },
                            {new AdjustTrainMark("2287", new TimeSpan(23,50,0)) },

                        }
                    };
                }
            }

            private static InitialData GetInitialDataFirstPhase_A(string member, StationType stationType, string station)
            {
                InitialData initData = CreateData();
                initData.Backup(CreateData());
                return initData;

                InitialData CreateData()
                {
                    return new InitialData(member, stationType, station)
                    {
                        _operationDuration = new Dictionary<OperationType, AdjustParam>
                    {
                        { OperationType.Fixation, new AdjustParam("Закрепление/снятие", "минут", 6) },
                        { OperationType.LocomotiveTechService, new AdjustParam("Техническое обслуживание локомотива на ПТОЛ", "минут", 120) },
                        { OperationType.ReduceBrake, new AdjustParam("Сокращенное опробование тормозов", "минут", 14) },
                        { OperationType.LocoCrewArrival, new AdjustParam("Явка локомотивной бригады", "минут", 24) },
                        { OperationType.ChangingCrew, new AdjustParam("Смена бригады", "минут", 14) },
                        { OperationType.TechService, new AdjustParam("Техническое обслуживание вагонов", "минут", 46) },
                    },
                        _arrivalMarks = new List<AdjustTrainMark>
                        {
                            {new AdjustTrainMark("2001", new TimeSpan(6,10,0)) },
                            {new AdjustTrainMark("2003", new TimeSpan(6,20,0)) },
                            {new AdjustTrainMark("2005", new TimeSpan(6,30,0)) {TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2007", new TimeSpan(7,30,0)) {TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2009", new TimeSpan(7,40,0)) {TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2011", new TimeSpan(8,00,0)) },
                            {new AdjustTrainMark("7003", new TimeSpan(8,30,0)) },
                            {new AdjustTrainMark("2013", new TimeSpan(9,30,0)) },
                            {new AdjustTrainMark("2015", new TimeSpan(9,50,0)) {TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2017", new TimeSpan(10,00,0)) {TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2019", new TimeSpan(10,30,0)) },
                            {new AdjustTrainMark("2021", new TimeSpan(11,30,0)) },
                            {new AdjustTrainMark("2023", new TimeSpan(11,40,0)) {TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2025", new TimeSpan(11,50,0)) {TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2027", new TimeSpan(12,20,0)) },
                            {new AdjustTrainMark("2029", new TimeSpan(14,00,0)) },
                            {new AdjustTrainMark("2031", new TimeSpan(14,10,0)) },
                            {new AdjustTrainMark("2033", new TimeSpan(14,20,0)) },
                            {new AdjustTrainMark("2035", new TimeSpan(14,30,0)) {TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2037", new TimeSpan(14,40,0)) },
                            {new AdjustTrainMark("2039", new TimeSpan(16,00,0)) {TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2041", new TimeSpan(16,10,0)) {TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2043", new TimeSpan(16,30,0)) },
                            {new AdjustTrainMark("2045", new TimeSpan(17,20,0)) },
                            {new AdjustTrainMark("2047", new TimeSpan(17,30,0)) { TrainType= TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2049", new TimeSpan(17,40,0)) },
                            {new AdjustTrainMark("2051", new TimeSpan(17,50,0)) },
                            {new AdjustTrainMark("2053", new TimeSpan(18,10,0)) },
                            {new AdjustTrainMark("2055", new TimeSpan(18,20,0)) },
                        },
                        _departureMarks = new List<AdjustTrainMark>
                        {
                            {new AdjustTrainMark("2201", new TimeSpan(7,0,0)) },
                            {new AdjustTrainMark("2203", new TimeSpan(7,30,0)) },
                            {new AdjustTrainMark("2205", new TimeSpan(8,0,0)) },
                            {new AdjustTrainMark("2207", new TimeSpan(8,30,0)) },
                            {new AdjustTrainMark("2209", new TimeSpan(9,0,0)) },
                            {new AdjustTrainMark("2211", new TimeSpan(9,30,0)) },
                            {new AdjustTrainMark("2213", new TimeSpan(10,0,0)) },
                            {new AdjustTrainMark("3801", new TimeSpan(9,10,0)) },
                            {new AdjustTrainMark("2215", new TimeSpan(10,30,0)) },
                            {new AdjustTrainMark("2217", new TimeSpan(11,0,0)) },
                            {new AdjustTrainMark("2219", new TimeSpan(11,30,0)) },
                            {new AdjustTrainMark("2221", new TimeSpan(12,0,0)) },
                            {new AdjustTrainMark("2223", new TimeSpan(12,30,0)) },
                            {new AdjustTrainMark("2225", new TimeSpan(13,0,0)) },
                            {new AdjustTrainMark("3803", new TimeSpan(13,10,0)) },
                            {new AdjustTrainMark("2227", new TimeSpan(13,30,0)) },
                            {new AdjustTrainMark("2229", new TimeSpan(14,0,0)) },
                            {new AdjustTrainMark("2231", new TimeSpan(14,30,0)) },
                            {new AdjustTrainMark("2233", new TimeSpan(15,0,0)) },
                            {new AdjustTrainMark("2235", new TimeSpan(15,30,0)) },
                            {new AdjustTrainMark("2237", new TimeSpan(16,0,0)) },
                            {new AdjustTrainMark("3805", new TimeSpan(15,10,0)) },
                            {new AdjustTrainMark("2239", new TimeSpan(16,30,0)) },
                            {new AdjustTrainMark("2241", new TimeSpan(17,0,0)) },
                            {new AdjustTrainMark("3807", new TimeSpan(17,20,0)) },
                            {new AdjustTrainMark("2243", new TimeSpan(17,30,0)) },
                            {new AdjustTrainMark("7005", new TimeSpan(17,50,0)) },
                            {new AdjustTrainMark("2245", new TimeSpan(18,0,0)) },
                            {new AdjustTrainMark("3809", new TimeSpan(18,10,0)) },
                            {new AdjustTrainMark("2247", new TimeSpan(18,30,0)) },
                            {new AdjustTrainMark("2249", new TimeSpan(19,00,0)) },
                            {new AdjustTrainMark("2251", new TimeSpan(19,30,0)) },
                            {new AdjustTrainMark("2253", new TimeSpan(20,00,0)) },
                            {new AdjustTrainMark("2255", new TimeSpan(20,30,0)) },
                            {new AdjustTrainMark("2257", new TimeSpan(21,00,0)) },
                            {new AdjustTrainMark("2259", new TimeSpan(21,30,0)) },
                            {new AdjustTrainMark("2261", new TimeSpan(21,40,0)) },
                            {new AdjustTrainMark("2263", new TimeSpan(21,50,0)) },
                        }
                    };
                }
            }

            private static InitialData GetInitialDataThirdPhase_A(string member, StationType stationType, string station)
            {
                InitialData initData = CreateData();
                initData.Backup(CreateData());
                return initData;

                InitialData CreateData()
                {
                    return new InitialData(member, stationType, station)
                    {
                        _operationDuration = new Dictionary<OperationType, AdjustParam>
                    {
                        {OperationType.Fixation, new AdjustParam("Закрепление/снятие", "минут", 6) },
                        {OperationType.LocomotiveTechService, new AdjustParam("Техническое обслуживание локомотива на ПТОЛ", "минут", 120) },
                        {OperationType.ReduceBrake, new AdjustParam("Сокращенное опробование тормозов", "минут", 14) },
                        {OperationType.LocoCrewArrival, new AdjustParam("Явка локомотивной бригады", "минут", 24) },
                        {OperationType.ChangingCrew, new AdjustParam("Смена бригады", "минут", 14) },
                        {OperationType.TechService, new AdjustParam("Техническое обслуживание вагонов", "минут", 46) },
                    },
                        _arrivalMarks = new List<AdjustTrainMark>
                        {
                       {new AdjustTrainMark("2001", new TimeSpan(6,20,0)) { TrainType=TrainType.P1LocoServeTrain } },
                       {new AdjustTrainMark("2003", new TimeSpan(6,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                       {new AdjustTrainMark("2005", new TimeSpan(7,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                       {new AdjustTrainMark("2007", new TimeSpan(7,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                       {new AdjustTrainMark("2009", new TimeSpan(8,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                       {new AdjustTrainMark("2011", new TimeSpan(8,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                       {new AdjustTrainMark("2013", new TimeSpan(9,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2015", new TimeSpan(9,50,0)){ TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2017", new TimeSpan(10,20,0)){ TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2019", new TimeSpan(10,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2021", new TimeSpan(11,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2023", new TimeSpan(11,50,0)){ TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2025", new TimeSpan(12,20,0)){ TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2027", new TimeSpan(12,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2029", new TimeSpan(13,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2031", new TimeSpan(13,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2033", new TimeSpan(14,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2035", new TimeSpan(14,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2037", new TimeSpan(15,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2039", new TimeSpan(15,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2041", new TimeSpan(16,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2043", new TimeSpan(16,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2045", new TimeSpan(17,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2047", new TimeSpan(17,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2049", new TimeSpan(18,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2051", new TimeSpan(18,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2053", new TimeSpan(19,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        {new AdjustTrainMark("2055", new TimeSpan(19,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                        },
                        _departureMarks = new List<AdjustTrainMark>
                        {
                            {new AdjustTrainMark("2201", new TimeSpan(6,50,0)) },
                            {new AdjustTrainMark("2203", new TimeSpan(7,20,0)) },
                            {new AdjustTrainMark("2205", new TimeSpan(7,50,0)) },
                            {new AdjustTrainMark("2207", new TimeSpan(8,20,0)) },
                            {new AdjustTrainMark("2209", new TimeSpan(8,50,0)) },
                            {new AdjustTrainMark("2211", new TimeSpan(9,20,0)) },
                            {new AdjustTrainMark("2213", new TimeSpan(9,50,0)) },
                            {new AdjustTrainMark("2215", new TimeSpan(10,20,0)) },
                            {new AdjustTrainMark("2217", new TimeSpan(10,50,0)) },
                            {new AdjustTrainMark("2219", new TimeSpan(11,20,0)) },
                            {new AdjustTrainMark("2221", new TimeSpan(11,50,0)) },
                            {new AdjustTrainMark("2223", new TimeSpan(12,20,0)) },
                            {new AdjustTrainMark("2225", new TimeSpan(12,50,0)) },
                            {new AdjustTrainMark("2227", new TimeSpan(13,20,0)) },
                            {new AdjustTrainMark("2229", new TimeSpan(13,50,0)) },
                            {new AdjustTrainMark("2231", new TimeSpan(14,20,0)) },
                            {new AdjustTrainMark("2233", new TimeSpan(14,50,0)) },
                            {new AdjustTrainMark("2235", new TimeSpan(15,20,0)) },
                            {new AdjustTrainMark("2237", new TimeSpan(15,50,0)) },
                            {new AdjustTrainMark("2239", new TimeSpan(16,20,0)) },
                            {new AdjustTrainMark("2241", new TimeSpan(16,50,0)) },
                            {new AdjustTrainMark("2243", new TimeSpan(17,20,0)) },
                            {new AdjustTrainMark("2245", new TimeSpan(17,50,0)) },
                            {new AdjustTrainMark("2247", new TimeSpan(18,20,0)) },
                            {new AdjustTrainMark("2249", new TimeSpan(18,50,0)) },
                            {new AdjustTrainMark("2251", new TimeSpan(19,20,0)) },
                            {new AdjustTrainMark("2253", new TimeSpan(19,50,0)) },
                            {new AdjustTrainMark("2255", new TimeSpan(20,20,0)) },
                        }
                    };
                }
            }

            private static InitialData GetInitialDataThirdPhase_B(string member, StationType stationType, string station)
            {
                InitialData initData = CreateData();
                initData.Backup(CreateData());
                return initData;

                InitialData CreateData()
                {
                    return new InitialData(member, stationType, station)
                    {
                        _operationDuration = new Dictionary<OperationType, AdjustParam>
                        {
                            {OperationType.Fixation, new AdjustParam("Закрепление/снятие", "минут", 6) },
                            {OperationType.LocomotiveTechService, new AdjustParam("Техническое обслуживание локомотива на ПТОЛ", "минут", 120) },
                            {OperationType.ReduceBrake, new AdjustParam("Сокращенное опробование тормозов", "минут", 14) },
                            {OperationType.LocoCrewArrival, new AdjustParam("Явка локомотивной бригады", "минут", 24) },
                            {OperationType.ChangingCrew, new AdjustParam("Смена бригады", "минут", 14) },
                            {OperationType.TechService, new AdjustParam("Техническое обслуживание вагонов", "минут", 46) },
                        },
                        _arrivalMarks = new List<AdjustTrainMark>
                        {
                            {new AdjustTrainMark("2201", new TimeSpan(12,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2203", new TimeSpan(13,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2205", new TimeSpan(13,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2207", new TimeSpan(14,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2209", new TimeSpan(14,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2211", new TimeSpan(15,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2213", new TimeSpan(15,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2215", new TimeSpan(16,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2217", new TimeSpan(16,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2219", new TimeSpan(17,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2221", new TimeSpan(17,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2223", new TimeSpan(18,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2225", new TimeSpan(18,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2227", new TimeSpan(19,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2229", new TimeSpan(19,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2231", new TimeSpan(20,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2233", new TimeSpan(20,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2235", new TimeSpan(21,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2237", new TimeSpan(21,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2239", new TimeSpan(22,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2241", new TimeSpan(22,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2243", new TimeSpan(23,20,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2245", new TimeSpan(23,50,0)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2247", new TimeSpan(0,20,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2249", new TimeSpan(0,50,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2251", new TimeSpan(1,20,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2253", new TimeSpan(1,50,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.P1LocoServeTrain }},
                            {new AdjustTrainMark("2255", new TimeSpan(2,20,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.P1LocoServeTrain }},
                        },
                        _departureMarks = new List<AdjustTrainMark>
                        {
                            {new AdjustTrainMark("2401", new TimeSpan(13,20,0)) },
                            {new AdjustTrainMark("2403", new TimeSpan(13,50,0)) },
                            {new AdjustTrainMark("2405", new TimeSpan(14,20,0)) },
                            {new AdjustTrainMark("2407", new TimeSpan(14,50,0)) },
                            {new AdjustTrainMark("2409", new TimeSpan(15,20,0)) },
                            {new AdjustTrainMark("2411", new TimeSpan(15,50,0)) },
                            {new AdjustTrainMark("2413", new TimeSpan(16,20,0)) },
                            {new AdjustTrainMark("2415", new TimeSpan(16,50,0)) },
                            {new AdjustTrainMark("2417", new TimeSpan(17,20,0)) },
                            {new AdjustTrainMark("2419", new TimeSpan(17,50,0)) },
                            {new AdjustTrainMark("2421", new TimeSpan(18,20,0)) },
                            {new AdjustTrainMark("2423", new TimeSpan(18,50,0)) },
                            {new AdjustTrainMark("2425", new TimeSpan(19,20,0)) },
                            {new AdjustTrainMark("2427", new TimeSpan(19,50,0)) },
                            {new AdjustTrainMark("2429", new TimeSpan(20,20,0)) },
                            {new AdjustTrainMark("2431", new TimeSpan(20,50,0)) },
                            {new AdjustTrainMark("2433", new TimeSpan(21,20,0)) },
                            {new AdjustTrainMark("2435", new TimeSpan(21,50,0)) },
                            {new AdjustTrainMark("2437", new TimeSpan(22,20,0)) },
                            {new AdjustTrainMark("2439", new TimeSpan(22,50,0)) },
                            {new AdjustTrainMark("2441", new TimeSpan(23,20,0)) },
                            {new AdjustTrainMark("2443", new TimeSpan(23,50,0)) },
                            {new AdjustTrainMark("2445", new TimeSpan(0,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2447", new TimeSpan(0,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2449", new TimeSpan(1,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2451", new TimeSpan(1,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2453", new TimeSpan(2,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2455", new TimeSpan(2,50,0)+TimeSpan.FromDays(1)) },
                        }
                    };
                }
            }

            private static InitialData GetInitialDataThirdPhase_V(string member, StationType stationType, string station)
            {
                InitialData initData = CreateData();
                initData.Backup(CreateData());
                return initData;

                InitialData CreateData()
                {
                    return new InitialData(member, stationType, station)
                    {
                        _operationDuration = new Dictionary<OperationType, AdjustParam>
                        {
                            {OperationType.Fixation, new AdjustParam("Закрепление/снятие", "минут", 6) },
                            {OperationType.ReduceBrake, new AdjustParam("Сокращенное опробование тормозов", "минут", 14) },
                            {OperationType.TechService, new AdjustParam("Техническое обслуживание вагонов", "минут", 46) },
                            {OperationType.CommercialInspection, new AdjustParam("Коммерческий осмотр", "минут", 34)  },
                            {OperationType.AcceptanceAndDelivery, new AdjustParam("Приемо-сдаточные операции", "минут", 16) },
                            {OperationType.Unloading, new AdjustParam("Выгрузка", "минут", 120) },
                            {OperationType.Loading, new AdjustParam("Погрузка", "минут", 180) },
                        },
                        _arrivalMarks = new List<AdjustTrainMark>
                        {
                            {new AdjustTrainMark("2401", new TimeSpan(19,20,0)) { TrainType=TrainType.P2ShuntingTrain, LoadingTrackOne=RailwayTrack.Factory_1, LoadingTrackTwo=RailwayTrack.Factory_4}},
                            {new AdjustTrainMark("2403", new TimeSpan(19,50,0)) { TrainType=TrainType.UsualTrain } },
                            {new AdjustTrainMark("2405", new TimeSpan(20,20,0)) { TrainType=TrainType.UsualTrain } },
                            {new AdjustTrainMark("2407", new TimeSpan(20,50,0)) { TrainType=TrainType.P2ShuntingTrain, LoadingTrackOne=RailwayTrack.Factory_2, LoadingTrackTwo=RailwayTrack.Factory_3 }},
                            {new AdjustTrainMark("2409", new TimeSpan(21,20,0)) { TrainType=TrainType.UsualTrain }},
                            {new AdjustTrainMark("2411", new TimeSpan(21,50,0)) { TrainType=TrainType.UsualTrain }},
                            {new AdjustTrainMark("2413", new TimeSpan(22,20,0)) { TrainType=TrainType.P2ShuntingTrain, LoadingTrackOne=RailwayTrack.Factory_1, LoadingTrackTwo=RailwayTrack.Factory_4 }},
                            {new AdjustTrainMark("2415", new TimeSpan(22,50,0)) { TrainType=TrainType.UsualTrain }},
                            {new AdjustTrainMark("2417", new TimeSpan(23,20,0)) { TrainType=TrainType.UsualTrain }},
                            {new AdjustTrainMark("2419", new TimeSpan(23,50,0)) { TrainType=TrainType.P2ShuntingTrain, LoadingTrackOne=RailwayTrack.Factory_2, LoadingTrackTwo=RailwayTrack.Factory_3 }},
                            {new AdjustTrainMark("2421", new TimeSpan(0,20,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.UsualTrain }},
                            {new AdjustTrainMark("2423", new TimeSpan(0,50,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.UsualTrain }},
                            {new AdjustTrainMark("2425", new TimeSpan(1,20,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.P2ShuntingTrain, LoadingTrackOne=RailwayTrack.Factory_2, LoadingTrackTwo=RailwayTrack.Factory_3 }},
                            {new AdjustTrainMark("2427", new TimeSpan(1,50,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.UsualTrain }},
                            {new AdjustTrainMark("2429", new TimeSpan(2,20,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.UsualTrain }},
                            {new AdjustTrainMark("2431", new TimeSpan(2,50,0)+TimeSpan.FromDays(1)) { TrainType = TrainType.P2ShuntingTrain, LoadingTrackOne = RailwayTrack.Factory_2, LoadingTrackTwo = RailwayTrack.Factory_3}},
                            {new AdjustTrainMark("2433", new TimeSpan(3,20,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.UsualTrain }},
                            {new AdjustTrainMark("2435", new TimeSpan(3,50,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.UsualTrain }},
                            {new AdjustTrainMark("2437", new TimeSpan(4,20,0)+TimeSpan.FromDays(1)) { TrainType = TrainType.P2ShuntingTrain, LoadingTrackOne = RailwayTrack.Factory_1, LoadingTrackTwo = RailwayTrack.Factory_4}},
                            {new AdjustTrainMark("2439", new TimeSpan(4,50,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.UsualTrain }},
                            {new AdjustTrainMark("2441", new TimeSpan(5,20,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.UsualTrain }},
                            {new AdjustTrainMark("2443", new TimeSpan(5,50,0)+TimeSpan.FromDays(1)) { TrainType = TrainType.P2ShuntingTrain, LoadingTrackOne = RailwayTrack.Factory_1, LoadingTrackTwo = RailwayTrack.Factory_4}},
                            {new AdjustTrainMark("2445", new TimeSpan(6,20,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.UsualTrain }},
                            {new AdjustTrainMark("2447", new TimeSpan(6,50,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.UsualTrain }},
                            {new AdjustTrainMark("2449", new TimeSpan(7,20,0)+TimeSpan.FromDays(1)) { TrainType = TrainType.P2ShuntingTrain, LoadingTrackOne = RailwayTrack.Factory_1, LoadingTrackTwo = RailwayTrack.Factory_4}},
                            {new AdjustTrainMark("2451", new TimeSpan(7,50,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.UsualTrain }},
                            {new AdjustTrainMark("2453", new TimeSpan(8,20,0)+TimeSpan.FromDays(1)) { TrainType=TrainType.UsualTrain }},
                            {new AdjustTrainMark("2455", new TimeSpan(8,50,0)+TimeSpan.FromDays(1)) { TrainType = TrainType.P2ShuntingTrain, LoadingTrackOne = RailwayTrack.Factory_2, LoadingTrackTwo = RailwayTrack.Factory_3}},
                        },
                        _departureMarks = new List<AdjustTrainMark>
                        {
                            {new AdjustTrainMark("2601", new TimeSpan(19,50,0)) },
                            {new AdjustTrainMark("2603", new TimeSpan(20,20,0)) },
                            {new AdjustTrainMark("2605", new TimeSpan(20,50,0)) },
                            {new AdjustTrainMark("2607", new TimeSpan(21,20,0)) },
                            {new AdjustTrainMark("2609", new TimeSpan(21,50,0)) },
                            {new AdjustTrainMark("2611", new TimeSpan(22,20,0)) },
                            {new AdjustTrainMark("2613", new TimeSpan(22,50,0)) },
                            {new AdjustTrainMark("2615", new TimeSpan(23,20,0)) },
                            {new AdjustTrainMark("2617", new TimeSpan(23,50,0)) },
                            {new AdjustTrainMark("2619", new TimeSpan(0,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2621", new TimeSpan(0,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2627", new TimeSpan(2,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2629", new TimeSpan(2,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2625", new TimeSpan(1,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2631", new TimeSpan(3,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2633", new TimeSpan(3,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2635", new TimeSpan(4,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2637", new TimeSpan(4,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2639", new TimeSpan(5,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2641", new TimeSpan(5,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2623", new TimeSpan(1,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2643", new TimeSpan(6,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2645", new TimeSpan(6,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2647", new TimeSpan(7,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2649", new TimeSpan(7,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2651", new TimeSpan(8,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2653", new TimeSpan(8,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2655", new TimeSpan(9,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2657", new TimeSpan(9,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2659", new TimeSpan(10,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2661", new TimeSpan(10,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2663", new TimeSpan(11,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2665", new TimeSpan(11,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2667", new TimeSpan(12,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2669", new TimeSpan(12,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2671", new TimeSpan(13,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2673", new TimeSpan(13,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2675", new TimeSpan(14,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2677", new TimeSpan(14,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2679", new TimeSpan(15,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2681", new TimeSpan(15,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2683", new TimeSpan(16,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2685", new TimeSpan(16,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2687", new TimeSpan(17,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2689", new TimeSpan(17,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2691", new TimeSpan(18,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2693", new TimeSpan(18,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2695", new TimeSpan(19,20,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2697", new TimeSpan(19,50,0)+TimeSpan.FromDays(1)) },
                            {new AdjustTrainMark("2699", new TimeSpan(20,20,0)+TimeSpan.FromDays(1)) },

                        }
                    };
                }
            }
        }
    }
}


