using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Imsat.Game.Model.Entities
{
    public class Station : IMistakeContainer
    {
        private readonly List<IMistake> _mistakes = new List<IMistake>();
        public IEnumerable<IMistake> Mistakes => _mistakes;

        public string Name => "Станция";

        public void AddMistake(IMistake mistake)
        {
            _mistakes.Add(mistake);
        }
    }
}
