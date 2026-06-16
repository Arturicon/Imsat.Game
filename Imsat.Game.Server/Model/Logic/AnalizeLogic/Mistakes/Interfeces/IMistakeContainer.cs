using System.Collections.Generic;

namespace Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces
{
    public interface IMistakeContainer
    {
        string Name { get; }
        IEnumerable<IMistake> Mistakes { get; }
        void AddMistake(IMistake mistake);
    }
}
