using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.CheckMistakes;
using Imsat.Game.Model.AnalizeLogic.Mistakes;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Checkers;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First.New;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second.New;
using Imsat.Game.Model.AnalizeLogic.Ranking;
using Imsat.Game.Model.AnalizeLogic.Ranking.Aspects;
using Imsat.Game.Model.AnalizeLogic.TrainBuilders;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Imsat.Game.Model.Settings
{
    //данные вшитые в систему
    public class BuildData
    {
        private BuildData(string[] nonApplicablePatterns, string[] applicablePatterns, IEnumerable<Type> mistakesCheckerTypes,
            IEnumerable<Type> paramTypes, ITrainBuilder trainBuilder, Dictionary<Type, double[]> rankingAspectsInfo)
        {
            NonApplicablePatterns = nonApplicablePatterns;
            ApplicablePatterns = applicablePatterns;
            MistakesCheckerTypes = mistakesCheckerTypes;
            ParamTypes = paramTypes;
            TrainBuilder = trainBuilder;
            RankingAspectsInfo = rankingAspectsInfo;
        }

        public string[] NonApplicablePatterns { get; }
        public string[] ApplicablePatterns { get; }
        public IEnumerable<Type> MistakesCheckerTypes { get; }
        public IEnumerable<Type> ParamTypes { get; }
        public ITrainBuilder TrainBuilder { get; }

        public Dictionary<Type, double[]> RankingAspectsInfo { get; }

        public class Factory
        {
            public static BuildData Create(Phase phase, string stationName)
            {
                if (phase == Phase.First)
                {
                    return CreateFirstStationBuildData_1();
                }
                else if (phase == Phase.Second)
                {
                    return CreateSecondStationBuildData_1();
                }
                else if (phase == Phase.Third)
                {
                    if(stationName.Equals(StationName.A))
                        return CreateFirstStationBuildData_2();
                    else if(stationName.Equals(StationName.B))
                        return CreateFirstStationBuildData_2();
                    else if(stationName.Equals(StationName.V))
                        return CreateSecondStationBuildData_2();
                }
                throw new NotImplementedException();
            }

            private static BuildData CreateFirstStationBuildData_1()
            {
                var nonApplicablePatterns = new string[] { @"locBrigades_\d+", @"ptoBrigade_\d+", @"signalist_\d+" };
                var applicablePatterns = new string[] { @"\d{1}track_\d+", @"locTO_\d+", @"peregonBottom_\d+", @"peregonTop_\d+" };
                var mistakesCheckerTypes = new List<Type>
                {
                    typeof(MistakeCheckUncoupWithoutAnchors), typeof(MistakeCheckDepartureWithoutAnchors), typeof(MistakeCheckerBusyAcception), typeof(MistakeCheckerFour), typeof(MistakeCheckElementDuration),
                    typeof(MistakeCheckMark), typeof(MistakeCheckMarkTimes), typeof(MistakeCheckParallelOperations), typeof(MistakeCheckConnectionUncouplingAndLocoService),
                    typeof(MistakeCheckParallelLocoService), typeof(MistakeCheckerChangeCrewControl), typeof(MistakeCheckerMissingLocoService), typeof(MistakeCheckerMissingTrainP1),
                    typeof(MistakeCheckerCorrectSchedule), typeof(MistakeCheckerDoubleArriving), typeof(MistakeCheckerDoubleDeparture), /*typeof(MistakeCheckMissingMark),*/
                    typeof(MistakeCheckLocoCrewCount), typeof(MistakeCheckTrainType),
                    typeof(MistakeCheckDefault)
                };
                var paramTypes = new List<Type>
                {
                    typeof(ParameterCountArriving), typeof(ParameterCountDeparture), typeof(ParameterCountDowntime), typeof(ParameterCountLoceCrewEfficiency),
                    typeof(ParameterChangeCrewEfficiency), typeof(ParameterUsedLocomotiveCrew), typeof(ParameterUsedTrainMark), typeof(ParameterNotProdDowntime),
                    typeof(ParameterRatioPTOBusyness), typeof(ParameterCountSignalist), typeof(ParameterRatioPTOLBusyness),
                    typeof(ParameterCountNotArriving), typeof(ParameterCountDeparture_Reverse), typeof(ParameterChangeCrewEfficiency_OutStandard), typeof(ParameterCountDowntime_OutStandard),
                    typeof(ParameterCountSignalist_Reverse), typeof(ParameterRatioPTOBusyness_Reverse), typeof(ParameterUsedLocomotiveCrew_OutStandard), typeof(ParameterCountLoceCrewEfficiency_OutStandard)
                };
                var rankingAspects = new Dictionary<Type, double[]>
                {
                    {typeof(RankingAspectLocoUncopling), new double[] {1} },
                    {typeof(RankingAspectDepartureWithoutFixation), new double[] {1} },
                    {typeof(RankingAspectBusyAcepting), new double[] {1} },
                    {typeof(RankingAspectStopping), new double[] {1} },
                    {typeof(RankingAspectAcceptingTrains), new double[] {1.12, 0.04} },
                    {typeof(RankingAspectDepartureTrains), new double[] {1.4, 0.05} },
                    {typeof(RankingAspectDowntime), new double[] {1.5, 0.05} },
                    {typeof(RankingAspectLocoCrew), new double[] {1, 0.05} },
                    {typeof(RankingAspectCrewEfficiency), new double[] {1, 0.05} },
                    {typeof(RankingAspectUsedLocoCrew), new double[] {0.28, 0.01} },
                    {typeof(RankingAspectPTO), new double[] {0.3, 0.03} },
                    {typeof(RankingAspectSignalist), new double[] {0.3, 0.03} },

                };
                return new BuildData(nonApplicablePatterns, applicablePatterns, mistakesCheckerTypes, paramTypes, new TrainBuilderPhaseOne(), rankingAspects);
            }
            private static BuildData CreateFirstStationBuildData_2()
            {
                var nonApplicablePatterns = new string[] { @"locBrigades_\d+", @"ptoBrigade_\d+", @"signalist_\d+" };
                var applicablePatterns = new string[] { @"\d{1}track_\d+", @"locTO_\d+", @"peregonBottom_\d+", @"peregonTop_\d+" };
                var mistakesCheckerTypes = new List<Type>
                {
                    typeof(MistakeCheckUncoupWithoutAnchors), typeof(MistakeCheckDepartureWithoutAnchors), typeof(MistakeCheckerBusyAcception), typeof(MistakeCheckerFour), typeof(MistakeCheckElementDuration),
                    typeof(MistakeCheckMark), typeof(MistakeCheckMarkTimes), typeof(MistakeCheckParallelOperations), typeof(MistakeCheckConnectionUncouplingAndLocoService),
                    typeof(MistakeCheckParallelLocoService), typeof(MistakeCheckerChangeCrewControl), typeof(MistakeCheckerMissingLocoService), typeof(MistakeCheckerMissingTrainP1),
                    typeof(MistakeCheckerCorrectSchedule), typeof(MistakeCheckerDoubleArriving), typeof(MistakeCheckerDoubleDeparture), /*typeof(MistakeCheckMissingMark),*/
                    typeof(MistakeCheckLocoCrewCount), typeof(MistakeCheckTrainType),
                    typeof(MistakeCheckDefault)
                };
                var paramTypes = new List<Type>
                {
                    typeof(ParameterCountArriving), typeof(ParameterCountDeparture), typeof(ParameterCountDowntime), typeof(ParameterCountLoceCrewEfficiency),
                    typeof(ParameterChangeCrewEfficiency), typeof(ParameterUsedLocomotiveCrew), typeof(ParameterUsedTrainMark), typeof(ParameterNotProdDowntime),
                    typeof(ParameterRatioPTOBusyness), typeof(ParameterCountSignalist), typeof(ParameterRatioPTOLBusyness),
                                        typeof(ParameterCountNotArriving), typeof(ParameterCountDeparture_Reverse), typeof(ParameterChangeCrewEfficiency_OutStandard), typeof(ParameterCountDowntime_OutStandard),
                    typeof(ParameterCountSignalist_Reverse), typeof(ParameterRatioPTOBusyness_Reverse), typeof(ParameterUsedLocomotiveCrew_OutStandard), typeof(ParameterCountLoceCrewEfficiency_OutStandard)

                };
                var rankingAspects = new Dictionary<Type, double[]>
                {
                    {typeof(RankingAspectLocoUncopling), new double[] {0.5} },
                    {typeof(RankingAspectDepartureWithoutFixation), new double[] { 0.5 } },
                    {typeof(RankingAspectBusyAcepting), new double[] { 0.5 } },
                    {typeof(RankingAspectStopping), new double[] { 0.5 } },
                    {typeof(RankingAspectAcceptingTrains), new double[] {0.56, 0.02} },
                    {typeof(RankingAspectDepartureTrains), new double[] {0.84, 0.03} },
                    {typeof(RankingAspectDowntime), new double[] {0.9, 0.02} },
                    {typeof(RankingAspectLocoCrew), new double[] {0.4, 0.02} },
                    {typeof(RankingAspectCrewEfficiency), new double[] {0.4, 0.02} },
                    {typeof(RankingAspectUsedLocoCrew), new double[] {0.28, 0.01} },
                    {typeof(RankingAspectPTO), new double[] {0.1, 0.01} },
                    {typeof(RankingAspectSignalist), new double[] {0.1, 0.01} },

                };
                return new BuildData(nonApplicablePatterns, applicablePatterns, mistakesCheckerTypes, paramTypes, new TrainBuilderPhaseOne(), rankingAspects);
            }

            private static BuildData CreateSecondStationBuildData_1()
            {
                var nonApplicablePatterns = new string[] { @"ptoBrigade_\d+", @"pkoBrigade_\d+", @"signalist_\d+", @"sostPoezdov_\d+", @"ps_\d+", @"manLoc_\d+", };
                var applicablePatterns = new string[] { @"\d{1}track_\d+", @"locTO_\d+", @"zavod\d_\d+", @"peregonBottom_\d+", @"peregonTop_\d+" };

                var mistakesCheckerTypes = new List<Type>
                {
                    typeof(MistakeCheckElementDuration), typeof(MistakeCheckerCorrectSchedule), typeof(MistakeCheckerDoubleArriving), typeof(MistakeCheckerDoubleDeparture),
                    typeof(MistakeCheckerFour), typeof(MistakeCheckerMissingTrainP2), typeof(MistakeCheckUncoupWithoutAnchors), typeof(MistakeCheckDepartureWithoutAnchors), typeof(MistakeCheckerBusyAcception),
                    typeof(MistakeCheckMark), typeof(MistakeCheckMarkTimes), typeof(MistakeCheckParallelOperations), typeof(MistakeCheckTrainType), typeof(MistakeCheckLoadingWays),
                    typeof(MistakeCheckDefault)
                };
                var paramTypes = new List<Type> { typeof(ParameterCountArriving), typeof(ParameterCountDeparture), typeof(ParameterDowntimeOfLocalTrains),
                    typeof(ParameterDowntimeOfUsualTrains), typeof(ParameterCountLoading), typeof(ParameterCountUnloading), typeof(ParameterCountMOP), typeof(ParameterCountSignalist),
                    typeof(ParametersCountSostPoezdov), typeof(ParametersCountReceiver), typeof(ParameterRatioPTOBusyness), typeof(ParameterCountAccepterTrains), typeof(ParameterCountShunting),
                    typeof(ParameterCountNotArriving), typeof(ParameterCountDeparture_Reverse), typeof(ParameterCountAccepterTrains_Reverse), typeof(ParameterCountLoading_OutStandard),
                    typeof(ParameterCountShunting_Reverse),typeof(ParameterCountUnloading_OutStandard),typeof(ParameterDowntimeOfUsualTrains_OutStandard), typeof(ParameterDowntimeOfLocalTrains_OutStandard),
                    typeof(ParametersCountReceiver_Reverse), typeof(ParametersCountSostPoezdov_Reverse)
                };

                var rankingAspects = new Dictionary<Type, double[]>
                {
                    {typeof(RankingAspectLocoUncopling), new double[] {1} },
                    {typeof(RankingAspectDepartureWithoutFixation), new double[] {1} },
                    {typeof(RankingAspectBusyAcepting), new double[] {1} },
                    {typeof(RankingAspectStopping), new double[] {1} },
                    {typeof(RankingAspectAcceptingTrains), new double[] {1.12, 0.04} },
                    {typeof(RankingAspectDepartureTrains), new double[] {1.4, 0.05} },
                    {typeof(RankingAspectDowntimeUsualTruck), new double[] {1.5, 0.05} },
                    {typeof(RankingAspectDowntimeLocalTruck), new double[] {2, 0.02} },
                    {typeof(RankingAspectLoadedPlan), new double[]{1.2, 0.12  }  },
                    {typeof(RankingAspectUnloadedPlan), new double[]{1.2, 0.12  }  },
                    {typeof(RankingAspectSignalist), new double[] {0.3, 0.03} },
                    {typeof(RankingAspectSostTrainBusyness), new double[] {0.3, 0.03} },
                    {typeof(RankingAspectReceiverBusyness), new double[] {0.3, 0.03} },
                    {typeof(RankingAspectPTO), new double[] {0.3, 0.03} },
                    {typeof(RankingAspectAccepterBusyness), new double[] {0.3, 0.03} },
                    {typeof(RankingAspecctShuntingBusyness), new double[] {0.3, 0.03} },
                };

                return new BuildData(nonApplicablePatterns, applicablePatterns, mistakesCheckerTypes, paramTypes, new TrainBuilderPhaseTwo(), rankingAspects);
            }

            private static BuildData CreateSecondStationBuildData_2()
            {
                var nonApplicablePatterns = new string[] { @"ptoBrigade_\d+", @"pkoBrigade_\d+", @"signalist_\d+", @"sostPoezdov_\d+", @"ps_\d+", @"manLoc_\d+", };
                var applicablePatterns = new string[] { @"\d{1}track_\d+", @"locTO_\d+", @"zavod\d_\d+", @"peregonBottom_\d+", @"peregonTop_\d+" };

                var mistakesCheckerTypes = new List<Type>
                {
                    typeof(MistakeCheckElementDuration), typeof(MistakeCheckerCorrectSchedule), typeof(MistakeCheckerDoubleArriving), typeof(MistakeCheckerDoubleDeparture),
                    typeof(MistakeCheckerFour), typeof(MistakeCheckerMissingTrainP2), typeof(MistakeCheckUncoupWithoutAnchors), typeof(MistakeCheckDepartureWithoutAnchors), typeof(MistakeCheckerBusyAcception),
                    typeof(MistakeCheckMark), typeof(MistakeCheckMarkTimes), typeof(MistakeCheckParallelOperations), typeof(MistakeCheckTrainType), typeof(MistakeCheckLoadingWays),
                    typeof(MistakeCheckDefault)
                };
                var paramTypes = new List<Type> { typeof(ParameterCountArriving), typeof(ParameterCountDeparture), typeof(ParameterDowntimeOfLocalTrains),
                    typeof(ParameterDowntimeOfUsualTrains), typeof(ParameterCountLoading), typeof(ParameterCountUnloading), typeof(ParameterCountMOP), typeof(ParameterCountSignalist),
                    typeof(ParametersCountSostPoezdov), typeof(ParametersCountReceiver), typeof(ParameterRatioPTOBusyness), typeof(ParameterCountAccepterTrains), typeof(ParameterCountShunting),
                                       typeof(ParameterCountNotArriving), typeof(ParameterCountDeparture_Reverse),  typeof(ParameterCountAccepterTrains_Reverse), typeof(ParameterCountLoading_OutStandard),
                    typeof(ParameterCountShunting_Reverse),typeof(ParameterCountUnloading_OutStandard),typeof(ParameterDowntimeOfUsualTrains_OutStandard), typeof(ParameterDowntimeOfLocalTrains_OutStandard),
                    typeof(ParametersCountReceiver_Reverse), typeof(ParametersCountSostPoezdov_Reverse)

                };

                var rankingAspects = new Dictionary<Type, double[]>
                {
                    {typeof(RankingAspectLocoUncopling), new double[] {0.5} },
                    {typeof(RankingAspectDepartureWithoutFixation), new double[] { 0.5 } },
                    {typeof(RankingAspectBusyAcepting), new double[] { 0.5 } },
                    {typeof(RankingAspectStopping), new double[] { 0.5 } },
                    {typeof(RankingAspectAcceptingTrains), new double[] {0.56, 0.02} },
                    {typeof(RankingAspectDepartureTrains), new double[] {0.84, 0.03} },
                    {typeof(RankingAspectDowntimeUsualTruck), new double[] {0.9, 0.03} },
                    {typeof(RankingAspectDowntimeLocalTruck), new double[] {1, 0.01} },
                    {typeof(RankingAspectLoadedPlan), new double[]{1.2, 0.12  }  },
                    {typeof(RankingAspectUnloadedPlan), new double[]{1.2, 0.12  }  },
                    {typeof(RankingAspectSignalist), new double[] {0.1, 0.01} },
                    {typeof(RankingAspectSostTrainBusyness), new double[] {0.1, 0.01} },
                    {typeof(RankingAspectReceiverBusyness), new double[] {0.1, 0.01} },
                    {typeof(RankingAspectPTO), new double[] {0.1, 0.01} },
                    {typeof(RankingAspectAccepterBusyness), new double[] {0.1, 0.01} },
                    {typeof(RankingAspecctShuntingBusyness), new double[] {0.1, 0.01} },
                };

                return new BuildData(nonApplicablePatterns, applicablePatterns, mistakesCheckerTypes, paramTypes, new TrainBuilderPhaseTwo(), rankingAspects);
            }
        }
    }
}
