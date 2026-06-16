using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Extensions;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{

    class MistakeCheckerDoubleArriving : IMistakeChecker
    {
        private readonly TrainCatalog _trainCatalog;
        public MistakeGroup MistakeGroup => MistakeGroup.Conceptual;
        public MistakeType MistakeType => MistakeType.DoubleArriving;
        public string MistakeMessage => MistakeType.GetDescription();

        public MistakeCheckerDoubleArriving(TrainCatalog trainCatalog)
        {
            this._trainCatalog = trainCatalog;
        }
        public void CheckMistakes()
        {
            var trains = _trainCatalog.Trains.Where(x => x.Contains<ArrivalOperation>());
            var trainArrivingAtOneTime = trains.GroupBy(x => x.StartTime);
            foreach (var group in trainArrivingAtOneTime)
            {
                if (group.Count() > 1)
                {
                    var ids = group.Select(x => x.GetOperation(typeof(ArrivalOperation)).Id).ToList();
                    foreach (var train in group)
                    {
                        train.AddMistake(new Mistake(MistakeMessage, "", MistakeType, ids, MistakeGroup));
                    }
                }
            }
        }
    }
}
