using Imsat.Formats.Udx.ProxiesApi.EntityProxy;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic.LinkHandlers;
using Imsat.Game.Model.Logic;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using System.Linq;
using Imsat.Game.Model.ParsingLogic;
using System.Xml;
using System.Runtime;
using System.IO;
using Imsat.Game.Model.AnalizeLogic.CheckMistakes;
using System.Threading.Tasks;
using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.Ranking;
using Imsat.Game.Model.AnalizeLogic.Mistakes;
using Imsat.Game.Model.AnalizeLogic.TrainBuilders;
using Imsat.Game.Model.Comparers;
using Imsat.Game.Model.Settings;
using Imsat.Formats.Udx;
using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.DTO;

namespace Imsat.Game.Model.ReportBuilders
{
    public class ReportBuilder : IReportBuilder
    {
        private ITrainBuilder _trainBuilder;
        private RankingCalculator _rankingCalculator;
        private MistakeCheckManager _mistakeCheckManager;
        private ParamReportBuilder _paramReportBuilder;


        public MemberReport CreateReport(Member member, ParamStandardSettings standardSettings, Phase currentPhase, int pageIndex, 
            TrainPatternsCatalog trainPatternsCatalog=null)
        {
            var memberReport = new MemberReport
            {
                DocPath = member.Path,
                PageIndex = pageIndex,
                MemberName = member.Name
            };
            var patterns = trainPatternsCatalog ?? TrainPatternsCatalog.Instance;
            PageProxy pageProxy = GetPageProxy(member, pageIndex);
            //TODO попробовать сделать параллельное выполенение
            foreach (var settings in member.Settings[currentPhase])
            {
                InitComponent(settings);
                ReadSettingsFromScheme(settings.SchemeData, pageProxy);
                var stationElements = GetStationElements(pageProxy, settings.SchemeData);
                var catalog = CreateOperationCatalog(pageProxy, settings, stationElements);
                var trainCatalog = _trainBuilder.GetTrainReport(catalog, settings.InitialData, patterns);
                var mistakeReport = GetMistakeReport(member, pageIndex, catalog, trainCatalog, settings);
                var paramReport = GetParamReport(catalog, trainCatalog, settings, standardSettings);
                var rankingReport = GetRankingReport(paramReport, settings, trainCatalog, mistakeReport, catalog);
                var report = GetStationResultReport(catalog, paramReport, mistakeReport, rankingReport, settings.SchemeData.StationName);
                memberReport.StationReports.Add(report);
            }
            memberReport.DefectiveOperations = memberReport.StationReports.SelectMany(x => x.UnknownOperation).ToList();
            memberReport.RankingReport = GetCommonRankingReport(memberReport.StationReports, memberReport.MemberName);
            return memberReport;
        }

        private RankingReport GetCommonRankingReport(IEnumerable<StationReport> stationReports, string member)
        {
            var memberRankingReports = new RankingReport() { Score = 0 };
            memberRankingReports.MemberName = member;
            foreach (var stationReport in stationReports)
            {
                foreach (var aspect in stationReport.RankingReport.Details)
                {
                    var aspectName = stationReports.Count() > 1 ? $"Станция {stationReport.StationName}. {aspect.Name}" : aspect.Name;
                    memberRankingReports.Details.Add(new RankAspect(aspectName, aspect.Score));
                }
                memberRankingReports.Score += stationReport.RankingReport.Score;
            }
            return memberRankingReports;
        }

        private void InitComponent(StationSettings settings)
        {
            _trainBuilder = settings.BuildData.TrainBuilder;
            _mistakeCheckManager = new MistakeCheckManager(settings.BuildData.MistakesCheckerTypes);
            _paramReportBuilder = new ParamReportBuilder(settings.BuildData.ParamTypes);
        }

        private IEnumerable<BslDBElementProxy> GetStationElements(PageProxy pageProxy, SchemeData schemeData)
        {
            try
            {
                var bslStations = pageProxy.DbElements.Where(x => x.Uri == "http://imsat.spb.ru/db/sutGraph/mainGraph");
                var bslStation = bslStations.First(x => x._.Attribute("stationName").Value.Trim() == schemeData.StationName);
                schemeData.Id = bslStation._.Attribute("id").Value;
                var linkService = LinksService.CreateFromPage(pageProxy);

                var allElements = linkService.EnumerateLinks().Where(x => x.Item2.Id == schemeData.Id || x.Item1.Id == schemeData.Id);
                var ids = allElements.Select(x => x.Item1.Id != bslStation.Id ? x.Item1.Id : x.Item2.Id).Distinct();
                return pageProxy.DbElements.Where(x => ids.Contains(x.Id));
            }
            catch
            {
                throw new Exception($"Страница \"{pageProxy.Name}\" не содержит станцию \"{schemeData.StationName}\"");
            }
        }

        private PageProxy GetPageProxy(Member memberPack, int pageIndex)
        {
            PageProxy pageProxy;
            try
            {
                var pxDox = new DocumentProxy(memberPack.XDoc.Root);
                pageProxy = pxDox.Pages.ToArray()[pageIndex];
            }
            catch
            {
                throw new Exception("Документ не содержит листа соответствующего данному раунду/этапу");
            }
            return pageProxy;
        }

        private void ReadSettingsFromScheme(SchemeData schemeData, PageProxy pageProxy)
        {
            var stations = pageProxy.DbElements.Where(x => x.Uri == "http://imsat.spb.ru/db/sutGraph/mainGraph");
            var requiredStation = stations.FirstOrDefault(x => x._.Attribute("stationName").Value.Trim() == schemeData.StationName);
            if (requiredStation is null)
                throw new Exception($"Рассматриваемый этап/раунд не содержит сетки \"{schemeData.StationName}\".");
            int durationTime, beginTime;

            try
            {
                durationTime = int.Parse(requiredStation._.Attribute("hourCount").Value.Trim());
                beginTime = int.Parse(requiredStation._.Attribute("startTime").Value.Trim());
            }
            catch
            {
                throw new Exception("Ошибка чтения атрибутов сетки.");
            }
            schemeData.WorkShift = TimeSpan.FromHours(durationTime);
            schemeData.Begin = TimeSpan.FromHours(beginTime);
            try
            {
                schemeData.LocomotiveCrew = pageProxy.DbElements
                .Where(x => x.Uri == "http://imsat.spb.ru/db/sutGraph/brappear")
                .Where(x => x._.Attribute("stationName").Value == schemeData.StationName)
                .Count();
            }
            catch
            {
                throw new Exception("Ошибка чтения атрибутов \"Явка локомотивной бригады\".");
            }
        }

        private RankingReport GetRankingReport(ParamReport paramReport, StationSettings stationSettings, TrainCatalog trainCatalog, MistakeReport mistakeReport, OperationCatalog operationCatalog)
        {
            var factory = new RankingFactory(paramReport, stationSettings, trainCatalog, mistakeReport, operationCatalog);
            _rankingCalculator = new RankingCalculator(factory, stationSettings.BuildData);
            return _rankingCalculator.GetRankingReport(mistakeReport.MemberName);
        }

        private StationReport GetStationResultReport(OperationCatalog catalog, ParamReport paramReport,
            MistakeReport mistakeReport, RankingReport rankingReport, string station)
        {
            return new StationReport
            {
                RankingReport = rankingReport,
                StationName = station,
                ParamReport = paramReport,
                MistakeReport = mistakeReport,
                UnknownOperation = catalog.GetDefectiveOperations<IOperation>().ToList(),
            };
        }

        private MistakeReport GetMistakeReport(Member memberPack, int pageIndex, OperationCatalog catalog, TrainCatalog trainCatalog, StationSettings stationSettings)
        {
            var mistakeReport = _mistakeCheckManager.CreateMistakeReport(trainCatalog, catalog, stationSettings);
            mistakeReport.StationName = stationSettings.StationName;
            mistakeReport.MemberName = memberPack.Name;
            mistakeReport.DocPath = memberPack.Path;
            mistakeReport.PageIndex = pageIndex;
            return mistakeReport;
        }
        public OperationCatalog CreateOperationCatalog(PageProxy pageProxy, StationSettings stationSettings, IEnumerable<BslDBElementProxy> fieldElements)
        {
            var catalog = new OperationCatalog();
            var operationFactory = new OperationFactory(stationSettings.SchemeData, pageProxy, stationSettings.BuildData.ApplicablePatterns, stationSettings.BuildData.NonApplicablePatterns);
            foreach (var pxElem in fieldElements)
            {
                if (operationFactory.TryCreateOperation(pxElem, out IOperation operation))
                    catalog.AddOperation(operation);
            }
            DefineIfTrainMarkActive(catalog);
            return catalog;
        }

        private ParamReport GetParamReport(OperationCatalog catalog, TrainCatalog trainReport, StationSettings fieldSettings, ParamStandardSettings standardSettings)
        {
            return _paramReportBuilder.GetParamReport(trainReport, catalog, fieldSettings, standardSettings);
        }

        private void DefineIfTrainMarkActive(OperationCatalog catalog)
        {
            var pathServices = catalog.GetOperations<TechServicePathOperation>();
            var marks = catalog.GetOperations<TrainMarkOperation>();
            foreach (var mark in marks)
            {
                foreach(var service in pathServices)
                {
                    if (CheckOverlapping(mark, service))
                    {
                        mark.Active = false;
                    }                       
                }
            }

            bool CheckOverlapping(TrainMarkOperation mark, TechServicePathOperation service)
            {
                if (mark.RailwayTrack != service.RailwayTrack)
                    return false;

                if (service.StartTime < mark.StartTime && service.EndTime > mark.EndTime)
                    return true;
                return false;
            }
        }
    }
}
