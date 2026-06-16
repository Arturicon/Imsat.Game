using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Entities.Trains;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Imsat.Game.Model.Entities
{
    public class TrainCatalog
    {
        public List<ITrain> Trains { get; set; } = new List<ITrain>();
        public IEnumerable<ITrain> CorrectTrains => Trains.Where(x => x.IsCorrect);
        public IEnumerable<ITrain> IncorrectTrains => Trains.Where(x => !x.IsCorrect);

        public List<Tuple<string, string>> ShuntingLinks { get; set; } = new List<Tuple<string, string>>(); //for second phase
    }
}
