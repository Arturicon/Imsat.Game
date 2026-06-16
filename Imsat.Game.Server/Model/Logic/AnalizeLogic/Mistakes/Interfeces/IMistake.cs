using Imsat.Game.DTO;
using System.Collections.Generic;

namespace Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces
{
    public interface IMistake
    {
        string Description { get; }
        string Subject { get; }
        MistakeType MistakeType { get; }
        IEnumerable<string> Ids { get; }
        MistakeGroup MistakeGroup { get; }
    }
}
