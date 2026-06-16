using Imsat.Formats.Udx;
using Imsat.Formats.Udx.ProxiesApi.EntityProxy;
using Imsat.Formats.Udx.ProxiesApi.Extensions;
using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.Model;
using Imsat.Game.Model.AnalizeLogic;
using Imsat.Game.Model.AnalizeLogic.CheckMistakes;
using Imsat.Game.Model.AnalizeLogic.Mistakes;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.Second;
using Imsat.Game.Model.AnalizeLogic.Ranking;
using Imsat.Game.Model.AnalizeLogic.Ranking.Aspects;
using Imsat.Game.Model.AnalizeLogic.TrainBuilders;
using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns;
using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns.Checkers;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Entities.Trains;
using Imsat.Game.Model.Extensions;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Logic.LinkHandlers;
using Imsat.Game.Model.ParsingLogic;
using Imsat.Game.Model.ReportBuilders;
using Imsat.Game.Model.Serialization;
using Imsat.Game.Model.Serialization.SettingSerialization;
using Imsat.Game.Model.Settings;
using Imsat.Game.Server.Model.ProxyEkptd;
using Imsat.Game.Server.Services.Implementation;
using Microsoft.VisualBasic.ApplicationServices;
using Minio;
using Moq;
using Newtonsoft.Json;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Reflection;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace TestProject
{
    public class TestModel
    {
        [SetUp]
        public void Setup()
        {
            Directory.CreateDirectory("Samples");
        }

        private string path = "Samples/scheme.udx";
        private string path2 = "Samples/батайск схема новая 04042023.udx";
        private string path3 = "Samples/sample3.udx";
        private string path4 = "Samples/sample4.udx";
        private string path5 = "Samples/Команда 2.udx";
        private string path6 = "Samples/phase2.udx";
        private string path7 = "Samples/phase2_2.udx";
        private string path8 = "Samples/phase2_3.udx";
        private string path9 = "Samples/phase3_1.udx";
        private string path10 = "Samples/sample 2_2(2).udx";
        private string path11 = "Samples/phase2_1.udx";
        string[] _nonApplicablePatterns = new string[] { @"locBrigades_\d+", @"ptoBrigade_\d+", @"signalist_\d+" };
        string[] _nonApplicablePatterns2 = new string[] { @"ptoBrigade_\d+", @"pkoBrigade_\d+", @"signalist_\d+", @"sostPoezdov_\d+", @"ps_\d+", @"manLoc_\d+" };
        string[] _applicablePatterns = new string[] { @"\d{1}track_\d+", @"locTO_\d+", @"peregonBottom_\d+", @"peregonTop_\d+" };
        string[] _applicablePatterns2 = new string[] { @"\d{1}track_\d+", @"locTO_\d+", @"zavod\d_\d+" };

        List<Type> _mistakesCheckerTypes = new List<Type>
            {
                typeof(MistakeCheckUncoupWithoutAnchors), typeof(MistakeCheckDepartureWithoutAnchors), typeof(MistakeCheckerBusyAcception), typeof(MistakeCheckerFour), typeof(MistakeCheckElementDuration),
                typeof(MistakeCheckMark), typeof(MistakeCheckMarkTimes), typeof(MistakeCheckParallelOperations), typeof(MistakeCheckConnectionUncouplingAndLocoService),
                typeof(MistakeCheckParallelLocoService), typeof(MistakeCheckerChangeCrewControl), typeof(MistakeCheckerMissingLocoService), typeof(MistakeCheckDefault)
    };


        [Test]
        public void Test_SecondPhaseTrainOperationOrder()
        {
            var reportBuilder = new ReportBuilder();
            var memberPak = Member.GetFromPath(path11);
            var report = reportBuilder.CreateReport(memberPak, new ParamStandardSettings(), Phase.Second, 0);
            foreach (var train in report.StationReports.First().MistakeReport.AllTrains)
            {
                if (train.Number == "2025")
                    Assert.That(!train.IsStructureCorrectness);
                else
                    Assert.That(train.IsStructureCorrectness);
            }
        }

        [Test]
        public void Test_CopyProperties()
        {
            var seetingsForCopy = new SystemSettingsDto
            {
                UpdateClientTime = 5,
                UpdateTimerIsOn = true,
                HighlightTime = 999,
                ParamStandardSetting = new ParamStandardSettings
                {
                    CrewEfficiencyTPCStandard = 123,
                    DowntimeOfLocalTrainsStandard = 534,
                    LoadingStandard = 0
                }
            };

            var originSettings = new SystemSettingsDto();
            originSettings.CopyProperties(seetingsForCopy);

            Assert.That(originSettings.UpdateClientTime, Is.EqualTo(seetingsForCopy.UpdateClientTime));
            Assert.That(originSettings.UpdateTimerIsOn, Is.EqualTo(seetingsForCopy.UpdateTimerIsOn));
            Assert.That(originSettings.HighlightTime, Is.EqualTo(seetingsForCopy.HighlightTime));
            Assert.That(originSettings.ParamStandardSetting.CrewEfficiencyTPCStandard, Is.EqualTo(seetingsForCopy.ParamStandardSetting.CrewEfficiencyTPCStandard));
            Assert.That(originSettings.ParamStandardSetting.DowntimeOfLocalTrainsStandard, Is.EqualTo(seetingsForCopy.ParamStandardSetting.DowntimeOfLocalTrainsStandard));
            Assert.That(originSettings.ParamStandardSetting.LoadingStandard, Is.EqualTo(seetingsForCopy.ParamStandardSetting.LoadingStandard));
        }


        [Test]
        public void Test_MissingTrain()
        {
            var reportBuilder = new ReportBuilder();
            var memberPak = Member.GetFromPath(path10);
            var report = reportBuilder.CreateReport(memberPak, new ParamStandardSettings(), Phase.Second, 1);
            var mistakeReport = report.StationReports.First().MistakeReport;

            var train2207 = mistakeReport.AllTrains.First(x => x.Number == "2207");
            var train2221 = mistakeReport.AllTrains.First(x => x.Number == "2221");
            var train2233 = mistakeReport.AllTrains.First(x => x.Number == "2233");

            Assert.That(train2207.Mistakes.Where(x => x.MistakeType == MistakeType.MissingTrain).Count, Is.EqualTo(0));
            Assert.That(train2221.Mistakes.Where(x => x.MistakeType == MistakeType.MissingTrain).Count, Is.EqualTo(3));
            Assert.That(train2233.Mistakes.Where(x => x.MistakeType == MistakeType.MissingTrain).Count, Is.EqualTo(6));
        }

        [Test]
        public void Test_CalculationResultClone()
        {
            var calculationResult = new CalculationResult
            {
                Errors = new List<string>
                {
                    "Mistake1", "Mistake2"
                },
                MistakePacks = new List<MistakePack>
                {
                    new MistakePack{Member="member1", Mistake=MistakeType.MissingTrain},
                },
                MemberReports = new List<MemberReportDto>
                {
                    new MemberReportDto
                    {
                        DefectiveOperations = new List<OperationDto>
                        {
                            new OperationDto
                            {
                                Mistakes = new List<MistakeDto>
                                {
                                    new MistakeDto()
                                }
                            }
                        },
                        StationReports = new List<StationReportDto> {}

                    }
                }
            };
            var clone = calculationResult.Clone();
            Assert.That(clone, Is.Not.Null);
            Assert.That(clone.Errors.Count(), Is.EqualTo(2));
            Assert.That(clone.Errors[1], Is.EqualTo("Mistake2"));
            Assert.That(clone.MistakePacks.First().Mistake, Is.EqualTo(MistakeType.MissingTrain));
            Assert.That(clone.MemberReports.Count(), Is.EqualTo(1));
            Assert.That(clone.MemberReports.First().DefectiveOperations.Count(), Is.EqualTo(1));
            Assert.That(clone.MemberReports.First().DefectiveOperations.First().Mistakes.Count(), Is.EqualTo(1));
        }

        [Test]
        public void Test_CalculateParams()
        {
            var xDoc = XDocument.Load(path);
            var pxDox = new DocumentProxy(xDoc.Root);
            var pxPage = pxDox.Pages.First();

            var settings = CreateSettingsFirstStation();
            var factory = new OperationFactory(settings.SchemeData, pxPage, _applicablePatterns, _nonApplicablePatterns);
            var catalog = new OperationCatalog();
            foreach (var pxElem in pxPage.DbElements)
            {
                if (factory.TryCreateOperation(pxElem, out IOperation operation))
                    catalog.AddOperation(operation);
            }

            var trainBulder = new TrainBuilderPhaseOne();
            var trainCatalog = trainBulder.GetTrainReport(catalog, null, TrainPatternsCatalog.Default);

            var mistakeChecker = new MistakeCheckManager(_mistakesCheckerTypes);
            mistakeChecker.CreateMistakeReport(trainCatalog, catalog, settings);

            var arrivings = new ParameterCountArriving(trainCatalog);
            var departures = new ParameterCountDeparture(trainCatalog);
            var pto = new ParameterRatioPTOBusyness(catalog, settings.SchemeData);
            var ptol = new ParameterRatioPTOLBusyness(catalog, settings.SchemeData);
            var signalist = new ParameterCountSignalist(catalog, settings.SchemeData);
            var usedMark = new ParameterUsedTrainMark(catalog, trainCatalog);
            var locomotiveCrew = new ParameterUsedLocomotiveCrew(catalog);

            var param1 = new ParameterCountDowntime(trainCatalog);
            var param2 = new ParameterCountLoceCrewEfficiency(trainCatalog);
            var param3 = new ParameterChangeCrewEfficiency(trainCatalog);
            var param4 = new ParameterNotProdDowntime(trainCatalog);

            arrivings.Calculate(); departures.Calculate(); pto.Calculate(); ptol.Calculate(); signalist.Calculate(); usedMark.Calculate(); locomotiveCrew.Calculate();
            param1.Calculate(); param2.Calculate(); param3.Calculate(); param4.Calculate();

            Assert.That(arrivings.Value, Is.EqualTo(14));
            Assert.That(departures.Value, Is.EqualTo(4));
            Assert.That(Math.Floor((double)pto.Value), Is.EqualTo(56));
            Assert.That(Math.Floor((double)ptol.Value), Is.EqualTo(41d));
            Assert.That(Math.Floor((double)signalist.Value), Is.EqualTo(0));

            //todo Поправить

            //Assert.That(usedMark.Value, Is.EqualTo(5)); //40%
            //Assert.That(locomotiveCrew.Value, Is.EqualTo(9)); //39%

            //Assert.That(param1.Value, Is.EqualTo(84.8));
            //Assert.That(param2.Value, Is.EqualTo(102.8));
            //Assert.That(param3.Value, Is.EqualTo(29.2));
            //Assert.That(param4.Value, Is.EqualTo(48));
        }


        [Test]
        public void Test_OperationLinkParsing()
        {
            var xDoc = XDocument.Load(path);
            var pxDox = new DocumentProxy(xDoc.Root);
            var pxPage = pxDox.Pages.First();
            var dbsElems = pxPage.DbElements;
            var setting = CreateSettingsFirstStation();
            var patterns2 = new string[] { @"\d{1}track_\d+", @"locTO_\d+", @"peregonBottom_\d+", @"peregonTop_\d+" };
            var linkParser = new LinkParser(pxPage, setting.SchemeData, patterns2);

            var expectedList = new List<Position>
            {
                new Position{RailwayTrack = RailwayTrack.Five, StartTime = setting.SchemeData.Begin+TimeSpan.FromMinutes(45 * 2), EndTime = setting.SchemeData.Begin + TimeSpan.FromMinutes(48 * 2)},
                new Position{RailwayTrack = RailwayTrack.One, StartTime =  setting.SchemeData.Begin+TimeSpan.FromMinutes(186 * 2), EndTime = setting.SchemeData.Begin + TimeSpan.FromMinutes(189 * 2)},
                new Position{RailwayTrack = RailwayTrack.Four, StartTime = setting.SchemeData.Begin + TimeSpan.FromMinutes(138 * 2), EndTime = setting.SchemeData.Begin + TimeSpan.FromMinutes(141 * 2)},
                new Position{RailwayTrack = RailwayTrack.Default, StartTime = null, EndTime = setting.SchemeData.Begin + TimeSpan.FromMinutes(44 * 2)},
                new Position{RailwayTrack = RailwayTrack.Default, StartTime = setting.SchemeData.Begin + TimeSpan.FromMinutes(23 * 2), EndTime = setting.SchemeData.Begin + TimeSpan.FromMinutes(83 * 2)},
                new Position{RailwayTrack = RailwayTrack.PeregonBottom, StartTime = setting.SchemeData.Begin + TimeSpan.FromMinutes(180 * 2), EndTime = setting.SchemeData.Begin + TimeSpan.FromMinutes(210 * 2)},
            };
            string id1 = "108", id2 = "21", id3 = "74", id5 = "148", id6 = "414";

            var res1 = linkParser.TryParseLinks(dbsElems.First(x => x.Id == id1), out Position position1);
            var res2 = linkParser.TryParseLinks(dbsElems.First(x => x.Id == id2), out Position position2);
            var res3 = linkParser.TryParseLinks(dbsElems.First(x => x.Id == id3), out Position position3);
            var res6 = linkParser.TryParseLinks(dbsElems.First(x => x.Id == id6), out Position position6);

            Assert.That(res1);
            Assert.That(res2);
            Assert.That(res3);
            Assert.That(res6);

            Assert.That(position1, Is.EqualTo(expectedList[0]));
            Assert.That(position2, Is.EqualTo(expectedList[1]));
            Assert.That(position3, Is.EqualTo(expectedList[2]));
            Assert.That(position6, Is.EqualTo(expectedList[5]));
        }


        [Test]
        public void Test_TimeMarkLineParsing()
        {
            var xDoc = XDocument.Load(path);
            var pxDox = new DocumentProxy(xDoc.Root);
            var pxPage = pxDox.Pages.First();
            var dbsElems = pxPage.DbElements;
            var setting = CreateSettingsFirstStation();

            var patterns2 = new string[] { @"\d{1}track_\d+", @"locTO_\d+", @"peregonBottom_\d+", @"peregonTop_\d+" };
            var linkParser = new LinkParser(pxPage, setting.SchemeData, patterns2); //!!!!!!!!
            var expectedList = new List<Position>
            {
                new Position{ RailwayTrack = RailwayTrack.PeregonTop, StartTime = setting.SchemeData.Begin + TimeSpan.FromMinutes(72 * 2), EndTime = null},
                new Position{ RailwayTrack = RailwayTrack.PeregonBottom, StartTime = setting.SchemeData.Begin + TimeSpan.FromMinutes(105 * 2), EndTime = null},
            };
            string id1 = "255", id2 = "304";

            var res1 = linkParser.TryParseLinks(dbsElems.First(x => x.Id == id1), out Position position1);
            var res2 = linkParser.TryParseLinks(dbsElems.First(x => x.Id == id2), out Position position2);

            Assert.That(res1);
            Assert.That(res2);
            Assert.That(position1, Is.EqualTo(expectedList[0]));
            Assert.That(position2, Is.EqualTo(expectedList[1]));
        }

        [Test]
        public void Test_OperationInitializer()
        {
            var xDoc = XDocument.Load(path);
            var pxDox = new DocumentProxy(xDoc.Root);
            var page = pxDox.Pages.First();
            var initializer = new OperationInitializer();
            var catalog = new OperationCatalog();

            foreach (var pxElem in page.DbElements)
            {
                if (initializer.TryGreateOperation(pxElem, out IOperation operation))
                    catalog.AddOperation(operation);
            }
            Assert.That(catalog.GetDefectiveOperations<ArrivalOperation>().Count(), Is.EqualTo(14));
            Assert.That(catalog.GetDefectiveOperations<DepartureOperation>().Count(), Is.EqualTo(11));
            Assert.That(catalog.GetDefectiveOperations<TechServiceOperation>().Count(), Is.EqualTo(14));
            Assert.That(catalog.GetDefectiveOperations<TrainMarkOperation>().Count(), Is.EqualTo(55));
            Assert.That(catalog.GetDefectiveOperations<LocoCrewArrivalOperation>().Count(), Is.EqualTo(9));
        }

        [Test]
        public void Test_OperationFactory()
        {
            var xDoc = XDocument.Load(path);
            var prDox = new DocumentProxy(xDoc.Root);
            var pxPage = prDox.Pages.First();

            var factory = new OperationFactory(CreateSettingsFirstStation().SchemeData, pxPage, _applicablePatterns, _nonApplicablePatterns);
            var catalog = new OperationCatalog();
            foreach (var pxElem in pxPage.DbElements)
            {
                if (factory.TryCreateOperation(pxElem, out IOperation operation))
                    catalog.AddOperation(operation);
            }

            Assert.That(catalog.GetOperations<FixationOperation>().Count(), Is.EqualTo(21));
            Assert.That(catalog.GetOperations<ChangingCrewOperation>().Count(), Is.EqualTo(10));
            Assert.That(catalog.GetOperations<LocoCrewArrivalOperation>().Count(), Is.EqualTo(9));
            Assert.That(catalog.GetOperations<SnowplowOperation>().Count(), Is.EqualTo(6));
            Assert.That(catalog.GetOperations<LocomotiveTechServiceOperation>().Count(), Is.EqualTo(5));
            Assert.That(catalog.GetOperations<ReduceBrakeOperation>().Count(), Is.EqualTo(11));
            Assert.That(catalog.GetOperations<TrainMarkOperation>().Count(), Is.EqualTo(55));
            Assert.That(catalog.GetOperations<TechServiceOperation>().Count(), Is.EqualTo(7));
            Assert.That(catalog.GetOperations<UncouplingOperation>().Count(), Is.EqualTo(10));
        }

        [Test]
        public void Test_ElemValueRead()
        {
            var xDoc = XDocument.Load(path);
            var pxDox = new DocumentProxy(xDoc.Root);
            var page = pxDox.Pages.First();
            var initializer = new OperationInitializer();

            var elem1 = page.DbElements.First(x => x.Id == "130");
            var elem2 = page.DbElements.First(x => x.Id == "204");
            var result1 = initializer.TryGreateOperation(elem1, out IOperation operation1);
            var result2 = initializer.TryGreateOperation(elem2, out IOperation operation2);


            Assert.That(result1, Is.True);
            Assert.That(result2, Is.True);
            Assert.That((operation2 as TechServiceOperation).TrainNumber, Is.EqualTo("2007"));
            Assert.That((operation1 as LocoCrewArrivalOperation).ScheduleTime, Is.EqualTo(TimeSpan.FromHours(9) + TimeSpan.FromMinutes(34)));
        }

        [Test]
        public void Test_TrainCorrectness()
        {
            var xDoc = XDocument.Load(path8);
            var pxDox = new DocumentProxy(xDoc.Root);
            var pxPage = pxDox.Pages.ToList()[2];

            var settings = CreateSettingsSecondStation();
            var factory = new OperationFactory(settings.SchemeData, pxPage, _applicablePatterns2, _nonApplicablePatterns2);
            var catalog = new OperationCatalog();
            foreach (var pxElem in pxPage.DbElements)
            {
                if (factory.TryCreateOperation(pxElem, out IOperation operation))
                    catalog.AddOperation(operation);
            }

            var trainBulder = new TrainBuilderPhaseTwo();
            var trainReport = trainBulder.GetTrainReport(catalog, settings.InitialData, TrainPatternsCatalog.Default);

            P2Train train2007 = trainReport.Trains.FirstOrDefault(x => x.Number == "2007") as P2Train;
            P2Train train2009 = trainReport.Trains.FirstOrDefault(x => x.Number == "2009") as P2Train;
            P2Train train2005 = trainReport.Trains.FirstOrDefault(x => x.Number == "2005") as P2Train;

            P2Train train2001 = trainReport.Trains.FirstOrDefault(x => x.Number == "2001") as P2Train;
            P2Train train2003 = trainReport.Trains.FirstOrDefault(x => x.Number == "2003") as P2Train;
            P2Train train2203 = trainReport.Trains.FirstOrDefault(x => x.Number == "2203") as P2Train;
            P2Train train2201 = trainReport.Trains.FirstOrDefault(x => x.Number == "2201") as P2Train;

            Assert.That(train2007.IsCorrect);
            Assert.That(train2005.IsCorrect);
            Assert.That(!train2009.IsCorrect);
            Assert.That(train2001.IsCorrect);
            Assert.That(train2003.IsCorrect);
            Assert.That(train2201.IsCorrect);
            Assert.That(train2203.IsCorrect);
        }

        [Test]
        public void Test_TrainBuilder()
        {
            var xDoc = XDocument.Load(path);
            var pxDox = new DocumentProxy(xDoc.Root);
            var pxPage = pxDox.Pages.First();

            var settings = CreateSettingsFirstStation();
            var factory = new OperationFactory(settings.SchemeData, pxPage, _applicablePatterns, _nonApplicablePatterns);
            var catalog = new OperationCatalog();
            foreach (var pxElem in pxPage.DbElements)
            {
                if (factory.TryCreateOperation(pxElem, out IOperation operation))
                    catalog.AddOperation(operation);
            }

            var trainBulder = new TrainBuilderPhaseOne();
            var trainReport = trainBulder.GetTrainReport(catalog, settings.InitialData, TrainPatternsCatalog.Default);

            P1Train train2009 = trainReport.Trains.FirstOrDefault(x => x.Number == "2009") as P1Train;
            P1Train train2001 = trainReport.Trains.FirstOrDefault(x => x.Number == "2001") as P1Train;
            P1Train train2007 = trainReport.Trains.FirstOrDefault(x => x.Number == "2007") as P1Train;
            P1Train train2019 = trainReport.Trains.FirstOrDefault(x => x.Number == "2019") as P1Train;

            Assert.That(train2009, Is.Not.Null);
            Assert.That(train2001, Is.Not.Null);
            Assert.That(train2019, Is.Not.Null);
            Assert.That(train2007, Is.Not.Null);

            Assert.That(trainReport.CorrectTrains.Count, Is.EqualTo(5));
            Assert.That(trainReport.IncorrectTrains.Count, Is.EqualTo(9));

            Assert.That(train2009[2] is UncouplingOperation);
            Assert.That(train2001[2] is ReduceBrakeOperation);
            Assert.That(train2019[1] is FixationOperation);

            Assert.That(train2001.ChangingCrew, Is.Not.Null);
            Assert.That(train2009.ChangingCrew, Is.Not.Null);
            Assert.That(train2019.ChangingCrew, Is.Not.Null);

            Assert.That(train2001.LocomotiveCrew, Is.Null);
            //Assert.That(train2019.LocomotiveCrew.ScheduleTime, Is.EqualTo(TimeSpan.Parse("10:04")));
            //Assert.That(train2009.LocomotiveCrew.ScheduleTime, Is.EqualTo(TimeSpan.Parse("08:34")));
        }

        [Test]
        public void Test_TrainPattern()
        {
            var train2000 = new P1Train();
            var train2001 = new P1Train();
            var train2002 = new P1Train();
            var train2003 = new P1Train();
            var btrain2004 = new P1Train();
            var btrain2005 = new P1Train();
            var btrain1001 = new P1Train();
            var train1002 = new P1Train();
            var train1003 = new P1Train();
            var train1004 = new P1Train();
            var train1005 = new P1Train();

            train2000.AddOperation(new ArrivalOperation(), new FixationOperation(), new ReduceBrakeOperation(),
                new FixationOperation(), new DepartureOperation());
            train2001.AddOperation(new ArrivalOperation(), new FixationOperation(), new ReduceBrakeOperation(),
                new FixationOperation(), new DepartureOperation());
            train2002.AddOperation(new ArrivalOperation(), new ReduceBrakeOperation(), new DepartureOperation());
            train2003.AddOperation(new ArrivalOperation(), new ReduceBrakeOperation(), new DepartureOperation());

            var arrival = new ArrivalOperation(); arrival.TrainType = TrainType.P1LocoServeTrain; //blue
            btrain2004.AddOperation(arrival, new FixationOperation(), new UncouplingOperation(), new TechServiceOperation(),
            new UncouplingOperation(), new ReduceBrakeOperation(), new FixationOperation(), new DepartureOperation());
            btrain2005.AddOperation(arrival, new FixationOperation(), new UncouplingOperation(), new TechServiceOperation(),
            new UncouplingOperation(), new ReduceBrakeOperation(), new FixationOperation(), new DepartureOperation());

            btrain1001.AddOperation(arrival, new FixationOperation(), new UncouplingOperation(), new TechServiceOperation(),
            new UncouplingOperation(), new ReduceBrakeOperation(), new ChangingCrewOperation(), new FixationOperation(), new DepartureOperation());
            train1002.AddOperation(new ArrivalOperation(), new ReduceBrakeOperation(),
                new FixationOperation(), new DepartureOperation());
            train1003.AddOperation(new ArrivalOperation(), new FixationOperation(), new FixationOperation(),
                new FixationOperation(), new DepartureOperation());
            train1004.AddOperation(new ArrivalOperation(), new FixationOperation(), new FixationOperation(),
                new FixationOperation());

            var trainPattern = new TrainCorrectnesCheckerFirstPhase(TrainPatternsCatalog.Default);
            Assert.That(trainPattern.CheckTrainCorrectness(train2000), Is.True);
            Assert.That(trainPattern.CheckTrainCorrectness(train2001), Is.True);
            Assert.That(trainPattern.CheckTrainCorrectness(train2002), Is.True);
            Assert.That(trainPattern.CheckTrainCorrectness(train2003), Is.True);
            Assert.That(trainPattern.CheckTrainCorrectness(btrain2004), Is.True);
            Assert.That(trainPattern.CheckTrainCorrectness(btrain2005), Is.True);

            Assert.That(trainPattern.CheckTrainCorrectness(btrain1001), Is.False);
            Assert.That(trainPattern.CheckTrainCorrectness(train1002), Is.False);
            Assert.That(trainPattern.CheckTrainCorrectness(train1003), Is.False);
            Assert.That(trainPattern.CheckTrainCorrectness(train1004), Is.False);
            Assert.That(trainPattern.CheckTrainCorrectness(train1005), Is.False);

        }

        [Test]
        public void Test_Mistakes()
        {
            var xDoc = XDocument.Load(path);
            var pxDox = new DocumentProxy(xDoc.Root);
            var pxPage = pxDox.Pages.First();

            var settings = CreateSettingsFirstStation();
            var factory = new OperationFactory(settings.SchemeData, pxPage, _applicablePatterns, _nonApplicablePatterns);
            var catalog = new OperationCatalog();
            foreach (var pxElem in pxPage.DbElements)
            {
                if (factory.TryCreateOperation(pxElem, out IOperation operation))
                    catalog.AddOperation(operation);
            }

            var trainBulder = new TrainBuilderPhaseOne();
            var trainReport = trainBulder.GetTrainReport(catalog, null, TrainPatternsCatalog.Default);

            var mistakeChecker = new MistakeCheckManager(_mistakesCheckerTypes);
            var report = mistakeChecker.CreateMistakeReport(trainReport, catalog, settings);


            Assert.That(report.AllTrains.Where(x => x.Mistakes.Any(y => y.MistakeType == MistakeType.UncouplingWithoutAnchors)).Count, Is.EqualTo(2));
            Assert.That(report.AllTrains.Where(x => x.Mistakes.Any(y => y.MistakeType == MistakeType.DepartureWithoutAnchors)).Count, Is.EqualTo(1));
            Assert.That(report.AllTrains.Where(x => x.Mistakes.Any(y => y.MistakeType == MistakeType.BusyRailway)).Count, Is.EqualTo(2));
            Assert.That(report.OtherMistakes.Where(x => x.MistakeType == MistakeType.PlanUnperformed).Count, Is.EqualTo(1));
        }


        [Test]
        public void Test_Mistakes2()
        {
            var xDoc = XDocument.Load(path2);
            var pxDox = new DocumentProxy(xDoc.Root);
            var pxPage = pxDox.Pages.First();

            var settings = CreateSettingsFirstStation();
            var factory = new OperationFactory(settings.SchemeData, pxPage, _applicablePatterns, _nonApplicablePatterns);
            var catalog = new OperationCatalog();
            foreach (var pxElem in pxPage.DbElements)
            {
                if (factory.TryCreateOperation(pxElem, out IOperation operation))
                    catalog.AddOperation(operation);
            }

            var trainBulder = new TrainBuilderPhaseOne();
            var trainReport = trainBulder.GetTrainReport(catalog, null, TrainPatternsCatalog.Default);

            var mistakeChecker = new MistakeCheckManager(_mistakesCheckerTypes);
            var report = mistakeChecker.CreateMistakeReport(trainReport, catalog, settings);

            Assert.That(report.AllTrains.Where(x => x.Mistakes.Any(y => y.MistakeType == MistakeType.UncouplingWithoutAnchors)).Count, Is.EqualTo(1));
            Assert.That(report.AllTrains.Where(x => x.Mistakes.Any(y => y.MistakeType == MistakeType.DepartureWithoutAnchors)).Count, Is.EqualTo(2));
            Assert.That(report.AllTrains.Where(x => x.Mistakes.Any(y => y.MistakeType == MistakeType.BusyRailway)).Count, Is.EqualTo(23));
        }


        [Test]
        public void Test_Saves()
        {
            //var settings1 = InitialData.Factory.Create("user1", StationType.First, "A");
            //settings1.ArrivalMarks.RemoveAt(0);
            //settings1.ArrivalMarks.Add(new AdjustTrainMark("666", new TimeSpan(12, 00, 00)));
            //var dic1 = new Dictionary<Phase, InitialData>() { { Phase.First, settings1 } };

            //var settings2 = InitialData.Factory.Create("user2", StationType.First, "A");
            //settings2.DepartureMarks.RemoveAt(0);
            //settings2.DepartureMarks.RemoveAt(0);
            //settings2.GetOperationSetting(typeof(ChangingCrewOperation)).Value = 20;
            //var dic2 = new Dictionary<Phase, InitialData>() { { Phase.First, settings2 } };

            //var jsonBuilder = new SettingJsonBuilder();
            //var clrDirector = new SettingsClrDirector(new Dictionary<Phase, InitialData>[] { dic1, dic2 });
            //clrDirector.Build(jsonBuilder);

            //var clrBuilder = new SettingsClrBuilder();
            //var jsonDirector = new SettingJsonDirector(jsonBuilder.Data);
            //jsonDirector.Build(clrBuilder);

            //var result = clrBuilder.Settings;

            //Assert.That(result.Count(), Is.EqualTo(2));
            //var first = result.First(x => x.Member == "user1").InitialDatas[Phase.First];
            //Assert.That(first.ArrivalMarks.Count(), Is.EqualTo(27));
            //var mark666 = first.ArrivalMarks.First(x => x.Title == "666");
            //Assert.That(mark666.Time, Is.EqualTo(new TimeSpan(12, 00, 00)));

            //var second = result.First(x => x.Member == "user2").InitialDatas[Phase.First];
            //Assert.That(second.DepartureMarks.Count(), Is.EqualTo(26));
            //Assert.That(second.GetOperationSetting(typeof(ChangingCrewOperation)).Value, Is.EqualTo(20));
        }

        [Test]
        public void Test_CheckMistakeParallelOperations()
        {
            //    var xDoc = XDocument.Load(path3);
            //    var pxDox = new DocumentProxy(xDoc.Root);
            //    var pxPage = pxDox.Pages.First();

            //    var factory = new OperationFactory(CreateSettingsFirstStation().SchemeData, pxPage, _applicablePatterns, _nonApplicablePatterns);
            //    var catalog = new OperationCatalog();
            //    foreach (var pxElem in pxPage.DbElements)
            //    {
            //        if (factory.TryCreateOperation(pxElem, out IOperation operation))
            //            catalog.AddOperation(operation);
            //    }

            //    var checker = new MistakeCheckParallelOperations();
            //    checker.CheckMistakes((x) => catalog);


            //    Assert.That(mistakes.Count, Is.EqualTo(9));
            //    Assert.That(mistakes.Any(x => CheckEqualElements(x.Ids, new string[] { "32", "33" })), Is.True);
            //    Assert.That(mistakes.Any(x => CheckEqualElements(x.Ids, new string[] { "38", "39" })), Is.True);
            //    Assert.That(mistakes.Any(x => CheckEqualElements(x.Ids, new string[] { "10", "16", "17" })), Is.True);
            //    Assert.That(mistakes.Any(x => CheckEqualElements(x.Ids, new string[] { "31", "10" })), Is.True);

            //    Assert.That(mistakes.Any(x => CheckEqualElements(x.Ids, new string[] { "35", "42", "43" })), Is.True);
            //    Assert.That(mistakes.Any(x => CheckEqualElements(x.Ids, new string[] { "35", "46", "44" })), Is.True);
            //    Assert.That(mistakes.Any(x => CheckEqualElements(x.Ids, new string[] { "42", "43", "45" })), Is.True);

            //    Assert.That(mistakes.Any(x => CheckEqualElements(x.Ids, new string[] { "47", "48", "50" })), Is.True);
            //    Assert.That(mistakes.Any(x => CheckEqualElements(x.Ids, new string[] { "49", "48", "50" })), Is.True);


            bool CheckEqualElements(IEnumerable<string> col1, IEnumerable<string> col2)
            {
                if (col1.Count() != col2.Count())
                    return false;

                var result = col1.Select(x => col2.Contains(x));
                return result.All(x => x);
            }
        }

        [Test]
        public void Test_CheckMistakesConnectionUncouplingAndLocoService()
        {
            var xDoc = XDocument.Load(path5);
            var pxDox = new DocumentProxy(xDoc.Root);
            var pxPage = pxDox.Pages.ToArray()[1];

            var settings = CreateSettingsFirstStation();
            var factory = new OperationFactory(settings.SchemeData, pxPage, _applicablePatterns, _nonApplicablePatterns);
            var catalog = new OperationCatalog();
            foreach (var pxElem in pxPage.DbElements)
            {
                if (factory.TryCreateOperation(pxElem, out IOperation operation))
                    catalog.AddOperation(operation);
            }

            var trainBulder = new TrainBuilderPhaseOne();
            var trainCatalog = trainBulder.GetTrainReport(catalog, null, TrainPatternsCatalog.Default);

            var manager = new MistakeCheckManager(new Type[] { typeof(MistakeCheckConnectionUncouplingAndLocoService), typeof(MistakeCheckParallelLocoService) });

            manager.CreateMistakeReport(trainCatalog, catalog, settings);

            Assert.That(trainCatalog.IncorrectTrains.Count, Is.EqualTo(5));
            Assert.That(trainCatalog.IncorrectTrains.First(x => x.Number == "2023").Mistakes.Count, Is.EqualTo(2));
            Assert.That(trainCatalog.IncorrectTrains.First(x => x.Number == "2025").Mistakes.Count, Is.EqualTo(2));
            Assert.That(trainCatalog.IncorrectTrains.First(x => x.Number == "2015").Mistakes.Count, Is.EqualTo(1));
            Assert.That(trainCatalog.IncorrectTrains.First(x => x.Number == "2017").Mistakes.Count, Is.EqualTo(1));
            Assert.That(trainCatalog.IncorrectTrains.First(x => x.Number == "2009").Mistakes.Count, Is.EqualTo(1));
        }

        [Test]
        public void Test_RankingCalculator()
        {
            //var mockDowntime = new Mock<ICalculatedParameter>();
            //mockDowntime.Setup(p => p.Value).Returns(133d);
            //var mockPto = new Mock<ICalculatedParameter>();
            //mockPto.Setup(p => p.Value).Returns(64d);

            //var mockParamReport = new Mock<ParamReport>();
            //mockParamReport.Setup(x => x.GetCalculatedParameter(typeof(ParameterCountDowntime))).Returns(mockDowntime.Object);
            //mockParamReport.Setup(x => x.GetCalculatedParameter(typeof(ParameterRatioPTOBusyness))).Returns(mockPto.Object);

            //var setting = CreateSettingsFirstStation();

            //IRankingAspect rankingAspectDowntime = new RankingAspectDowntime(mockParamReport.Object);
            //IRankingAspect rankingAspectPTO = new RankingAspectPTO(mockParamReport.Object);

            //var downtime = rankingAspectDowntime.GetLostScore();
            //var pTO = rankingAspectPTO.GetLostScore();

            ////Assert.That(acceptingTrains, Is.EqualTo(0.48));
            ////Assert.That(departureTrains, Is.EqualTo(0.96));
            //Assert.That(downtime, Is.EqualTo(0.65));
            //Assert.That(pTO, Is.EqualTo(0.21));
        }

        [Test]
        public void Test_SecondPhaseTrainBuilder()
        {
            var xDoc = XDocument.Load(path6);
            var pxDox = new DocumentProxy(xDoc.Root);
            var pxPage = pxDox.Pages.ToArray()[2];

            var settings = CreateSettingsSecondStation();
            settings.SchemeData.Begin = TimeSpan.FromHours(5);
            var factory = new OperationFactory(settings.SchemeData, pxPage, new string[] { @"\d{1}track_\d+", @"locTO_\d+", @"zavod\d_\d+" }, _nonApplicablePatterns);
            var catalog = new OperationCatalog();
            foreach (var pxElem in pxPage.DbElements)
            {
                if (factory.TryCreateOperation(pxElem, out IOperation operation))
                    catalog.AddOperation(operation);
            }

            var trainBuilderPhaseTwo = new TrainBuilderPhaseTwo();

            var trainCatalog = trainBuilderPhaseTwo.GetTrainReport(catalog, settings.InitialData, TrainPatternsCatalog.Default);
            P2Train train2001 = (P2Train)trainCatalog.Trains[0];
            P2Train train2005 = (P2Train)trainCatalog.Trains[1];
            P2Train train2003 = (P2Train)trainCatalog.Trains[2];
            P2Train train2201 = (P2Train)trainCatalog.Trains[4];
            P2Train train2203 = (P2Train)trainCatalog.Trains[5];

            Assert.That(trainCatalog.Trains.Count(), Is.EqualTo(6));
            Assert.That(train2001[9].GetType(), Is.EqualTo(typeof(FixationOperation)));
            Assert.That(train2001[9] is FixationOperation);
            Assert.That(train2001[13] is UncouplingShuntingOperation);
            Assert.That(train2201[0] is ShuntingWorkOperation);
            Assert.That(train2201[1] is AcceptanceAndDeliveryOperation);
            Assert.That(train2201[4] is ShuntingWorkOperation);
            Assert.That(train2201[14] is TechServiceOperation);

            Assert.That(train2005.Count(), Is.EqualTo(8));
            Assert.That(train2003.Count(), Is.EqualTo(11));
            Assert.That(train2203.Count(), Is.EqualTo(21));

            Assert.That(train2003[9] is FixationOperation);
            Assert.That(train2203[4] is ShuntingWorkOperation);

            Assert.That(trainCatalog.CorrectTrains.Count(), Is.EqualTo(3));
            Assert.That(trainCatalog.IncorrectTrains.Count(), Is.EqualTo(3));
        }

        [Test]
        public void Test_SecondPhaseGetShuntingLinks()
        {
            var shuntig1 = new ShuntingWorkOperation { TrainNumber = "2001" };
            var shuntig2 = new ShuntingWorkOperation { TrainNumber = "2201" };
            var shuntig3 = new ShuntingWorkOperation { TrainNumber = "2005" };
            var shuntig4 = new ShuntingWorkOperation { TrainNumber = "2205" };
            var shuntig5 = new ShuntingWorkOperation { TrainNumber = "2206" };
            var shuntig6 = new ShuntingWorkOperation { TrainNumber = "2002" };
            var shuntig7 = new ShuntingWorkOperation { TrainNumber = "2202" };

            shuntig1.InitData(TimeSpan.Parse("06:58:00"), TimeSpan.Parse("07:16:00"), RailwayTrack.Factory_1, OperationApplicability.Applicable);
            shuntig2.InitData(TimeSpan.Parse("10:52:00"), TimeSpan.Parse("11:12:00"), RailwayTrack.Factory_1, OperationApplicability.Applicable);
            shuntig3.InitData(TimeSpan.Parse("11:30:00"), TimeSpan.Parse("12:00:00"), RailwayTrack.Factory_1, OperationApplicability.Applicable);
            shuntig4.InitData(TimeSpan.Parse("12:20:00"), TimeSpan.Parse("12:50:00"), RailwayTrack.Factory_1, OperationApplicability.Applicable);
            shuntig5.InitData(TimeSpan.Parse("13:20:00"), TimeSpan.Parse("13:50:00"), RailwayTrack.Factory_1, OperationApplicability.Applicable);
            shuntig6.InitData(TimeSpan.Parse("12:20:00"), TimeSpan.Parse("12:50:00"), RailwayTrack.Factory_2, OperationApplicability.Applicable);
            shuntig7.InitData(TimeSpan.Parse("13:20:00"), TimeSpan.Parse("13:50:00"), RailwayTrack.Factory_2, OperationApplicability.Applicable);

            var catalog = new OperationCatalog();
            catalog.AddOperations(shuntig1, shuntig2, shuntig3, shuntig4, shuntig5, shuntig6, shuntig7);

            var trainBuilderPhaseTwo = new TrainBuilderPhaseTwo();
            var trainCatalog = trainBuilderPhaseTwo.GetTrainReport(catalog, CreateSettingsSecondStation().InitialData, TrainPatternsCatalog.Default);

            Assert.That(trainCatalog.ShuntingLinks.Count(), Is.EqualTo(3));
            Assert.That(trainCatalog.ShuntingLinks[1].Item1, Is.EqualTo("2005"));
            Assert.That(trainCatalog.ShuntingLinks[1].Item2, Is.EqualTo("2205"));
            Assert.That(trainCatalog.ShuntingLinks[0].Item2, Is.EqualTo("2201"));
            Assert.That(trainCatalog.ShuntingLinks[0].Item1, Is.EqualTo("2001"));
        }

        [Test]
        public void Test_SecondPhaseParams()
        {
            var xDoc = XDocument.Load(path7);
            var pxDox = new DocumentProxy(xDoc.Root);
            var pxPage = pxDox.Pages.ToArray()[2];

            var settings = CreateSettingsSecondStation();
            settings.SchemeData.Begin = TimeSpan.FromHours(5);
            var factory = new OperationFactory(settings.SchemeData, pxPage, _applicablePatterns2, _nonApplicablePatterns2);
            var catalog = new OperationCatalog();
            foreach (var pxElem in pxPage.DbElements)
            {
                if (factory.TryCreateOperation(pxElem, out IOperation operation))
                    catalog.AddOperation(operation);
            }

            var trainBuilderPhaseTwo = new TrainBuilderPhaseTwo();
            var trainCatalog = trainBuilderPhaseTwo.GetTrainReport(catalog, settings.InitialData, TrainPatternsCatalog.Default);

            var downtimeOfLocalTrain = new ParameterDowntimeOfLocalTrains(trainCatalog);
            var downtimeOfusualTrain = new ParameterDowntimeOfUsualTrains(trainCatalog);
            var loadings = new ParameterCountLoading(catalog);
            var pcat = new ParameterCountAccepterTrains(catalog, settings.SchemeData);
            var signalist = new ParameterCountSignalist(catalog, settings.SchemeData);
            var sost = new ParametersCountSostPoezdov(catalog, settings.SchemeData);
            var shunging = new ParameterCountShunting(catalog, settings.SchemeData);

            downtimeOfLocalTrain.Calculate();
            downtimeOfusualTrain.Calculate();
            loadings.Calculate();
            pcat.Calculate();
            signalist.Calculate();
            sost.Calculate();
            shunging.Calculate();

            Assert.That(downtimeOfLocalTrain.Value, Is.EqualTo(526.5));
            Assert.That(downtimeOfusualTrain.Value, Is.EqualTo(70));
            Assert.That(loadings.Value, Is.EqualTo(70));
            Assert.That(Math.Round((double)pcat.Value, 2), Is.EqualTo(5.56));
            Assert.That(Math.Round((double)signalist.Value, 1), Is.EqualTo(14.2));
            Assert.That(Math.Round((double)sost.Value, 1), Is.EqualTo(7.2));
            Assert.That(Math.Round((double)shunging.Value, 1), Is.EqualTo(10));
        }

        [Test]
        public void Test_NewOperationCatalogMethod()
        {
            //var xDoc = XDocument.Load(path9);
            //var pxDox = new DocumentProxy(xDoc.Root);
            //var pxPage = pxDox.Pages.ToArray()[0];

            //var reportBuilder = new ReportBuilder();
            //var catalog = reportBuilder.CreateOperationCatalog(pxPage, StationSettings.Factory.Create("user", "A", BuildOption.First), pxPage.DbElements);
            //var catalog2 = reportBuilder.CreateOperationCatalog(pxPage, StationSettings.Factory.Create("user", "Б", BuildOption.First), pxPage.DbElements);

            //Assert.That(catalog.GetOperations<IOperation>().Count(), Is.EqualTo(17));
            //Assert.That(catalog2.GetOperations<IOperation>().Count(), Is.EqualTo(14));
        }


        [Test]
        public void Test_ModelToDto()
        {
            var arrival = new ArrivalOperation
            {
                Id = "1",
                Applicability = OperationApplicability.Applicable,
                Name = "name1",
                TrainNumber = "1",
            };
            var locoCrew = new LocoCrewArrivalOperation
            {
                Id = "2",
                ScheduleTime = new TimeSpan(1, 2, 3, 4),
                Station = "station1"
            };
            var train1 = new P1Train { LocomotiveCrew = new LocoCrewArrivalOperation { Id = "1" }, LocomotiveTechService = new LocomotiveTechServiceOperation { Id = "2" } };
            train1.AddOperation(arrival);
            var arrivalDto = arrival.ToOperationDto();
            var locoCrewDto = locoCrew.ToOperationDto();
            var trainDto = train1.ToTrainDto();

            Assert.That(arrival.Id, Is.EqualTo(arrivalDto.Id));
            Assert.That(arrival.Applicability, Is.EqualTo(arrivalDto.Applicability));
            Assert.That(arrival.Name, Is.EqualTo(arrivalDto.Name));
            Assert.That(arrival.TrainNumber, Is.EqualTo(arrivalDto.TrainNumber));

            Assert.That(locoCrew.Id, Is.EqualTo(locoCrewDto.Id));
            Assert.That(locoCrew.ScheduleTime, Is.EqualTo(locoCrewDto.ScheduleTime));
            Assert.That(locoCrew.Station, Is.EqualTo(locoCrewDto.Station));

            Assert.That(trainDto.LocomotiveTechService.Id, Is.EqualTo(train1.LocomotiveTechService.Id));
            Assert.That(trainDto.LocomotiveCrew.Id, Is.EqualTo(train1.LocomotiveCrew.Id));
            Assert.That(trainDto.ChangingCrew, Is.Null);
        }

        [Test]
        public async Task Test_test()
        {
            var path = $"http://gdgd.ru?ff=Подвал";

            int CZTDirId = 6498;
            int WorkFieldDirId = 19557;
            int UsersDirId = 19596;
            int CommonDirId = 19597;

            WebNodeJsVtdApi _nodeJsVtdApi = new WebNodeJsVtdApi();
            var api = await _nodeJsVtdApi.Connect("http://192.168.1.5", 4000, "ekptd");
            var result = await _nodeJsVtdApi.Authorize("gev", "123qweASD");
            var proxyWorkField = ProxyEkptdDirectory.Create(api, UsersDirId);
            var child = proxyWorkField.ChildFolders.ToList();
        }

        [Test]
        public async Task Test_Pipe()
        {
            using var server = new NamedPipeServerStream("test_pipe", PipeDirection.InOut, 1);
            await server.WaitForConnectionAsync();
            using (StreamReader reader = new(server))
            using (StreamWriter writer = new(server))
            {
                string message = reader.ReadLine();

                writer.WriteLine("Message received");
                writer.Flush();
            }

        }

        [Test]
        public async Task Test_Minio()
        {
            try
            {
                var config = new
                {
                    Endpoint = "localhost:9000",
                    AccessKey = "minioadmin",
                    SecretKey = "minioadmin",
                    BucketName = "myapp-files",
                };
                var client = new MinioClient()
                 .WithEndpoint(config.Endpoint)
                 .WithCredentials(config.AccessKey, config.SecretKey)
                 .WithSSL(bool.Parse("false"))
                 .Build();

                var bucketExists = await client.BucketExistsAsync(new BucketExistsArgs().WithBucket(config.BucketName));
                if (!bucketExists)
                {
                    await client.MakeBucketAsync(new MakeBucketArgs().WithBucket(config.BucketName));
                }

            }
            catch(Exception ex)
            {

            }

        }


        private StationSettings CreateSettingsFirstStation()
        {
            var settings = StationSettings.Factory.Create("user1", "A", Phase.First, StationType.One);
            settings.SchemeData.Begin = TimeSpan.FromHours(6);
            settings.SchemeData.WorkShift = TimeSpan.FromHours(12);
            return settings;
        }

        private StationSettings CreateSettingsSecondStation()
        {
            var settings = StationSettings.Factory.Create("user1", "B", Phase.Second, StationType.Two);
            settings.SchemeData.Begin = TimeSpan.FromHours(6);
            settings.SchemeData.WorkShift = TimeSpan.FromHours(12);
            return settings;
        }
    }
}
