using System.Collections;
using System.Collections.Generic;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Entities.Trains;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    public class MistakeReport
    {
        public string MemberName { get; set; }
        public string StationName { get; set; }
        private readonly List<ITrain> _allTrain = new List<ITrain>();
        private readonly List<IMistakeContainer> _operationsWithMistake = new List<IMistakeContainer>();
        private readonly List<IMistake> _otherMistakes = new List<IMistake>();
        public IEnumerable<ITrain> AllTrains => _allTrain;
        public IEnumerable<IMistakeContainer> OperationsWithMistake => _operationsWithMistake;
        public IEnumerable<IMistake> OtherMistakes => _otherMistakes;
        public string DocPath { get; set; }
        public int PageIndex { get; set; }


        public void AddOperations(IEnumerable<IMistakeContainer> operations)
        {
            _operationsWithMistake.AddRange(operations);
        }

        public void AddTrains(IEnumerable<ITrain> mistakes)
        {
            _allTrain.AddRange(mistakes);
        }

        public void AddMistakes(IEnumerable<IMistake> mistakes)
        {
            _otherMistakes.AddRange(mistakes);
        }
        public void AddMistake(IMistake mistake)
        {
            _otherMistakes.Add(mistake);
        }
    }
}
