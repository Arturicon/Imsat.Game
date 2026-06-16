using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Extensions;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    class MistakeCheckerDoubleDeparture : IMistakeChecker
    {
        private readonly TrainCatalog _trainCatalog;
        public MistakeGroup MistakeGroup => MistakeGroup.Conceptual;
        public MistakeType MistakeType => MistakeType.DoubleDeparture;
        public string MistakeMessage => MistakeType.GetDescription();

        public MistakeCheckerDoubleDeparture(TrainCatalog trainCatalog)
        {
            this._trainCatalog = trainCatalog;
        }
        public void CheckMistakes()
        {
            //var trainWithEqualNumbers = _trainCatalog.Trains
            //    .Where(x => x.TryGetOperation(out DepartureOperation departure))
            //    .GroupBy(x => x.GetOperation<DepartureOperation>().TrainNumber);

            var traiDepartureAtOneTime = _trainCatalog.Trains.Where(x => x.Contains<DepartureOperation>()).GroupBy(x => x.EndTime);

            foreach (var group in traiDepartureAtOneTime)
            {
                if (group.Count() > 1)
                {
                    var ids = group.Select(x => x.GetOperation(typeof(DepartureOperation)).Id);
                    foreach (var train in group)
                    {
                        train.AddMistake(new Mistake(MistakeMessage, "", MistakeType, ids, MistakeGroup));
                    }
                }
            }
        }
    }
}
