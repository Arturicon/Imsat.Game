using Imsat.Game.Model.AnalizeLogic.Mistakes;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    class MistakeCheckManager
    {
        private readonly IEnumerable<Type> _mistakesCheckerTypes;
        private List<IMistakeChecker> _checkers;
        public MistakeCheckManager(IEnumerable<Type> mistakesCheckerTypes)
        {
            _mistakesCheckerTypes = mistakesCheckerTypes;
        }

        public MistakeReport CreateMistakeReport(TrainCatalog trainCatalog, OperationCatalog catalog, StationSettings fieldSettings)
        {
            var report = new MistakeReport();
            var checkerFactory = new MistakeCheckerFactory(catalog, trainCatalog, report, fieldSettings);

            CreateMistakeCheckers(checkerFactory);

            foreach (var checker in _checkers)
            {
                checker.CheckMistakes();
            }
            report.AddTrains(trainCatalog.Trains);
            report.AddOperations(catalog.GetOperations<IOperation>().Select(x => x as IMistakeContainer).Where(x => x.Mistakes.Any()));

            return report;
        }

        private void CreateMistakeCheckers(MistakeCheckerFactory checkerFactory)
        {
            _checkers = new List<IMistakeChecker>();
            foreach (var type in _mistakesCheckerTypes)
                _checkers.Add(checkerFactory.CreateMistakeChecker(type));
        }
    }
}
