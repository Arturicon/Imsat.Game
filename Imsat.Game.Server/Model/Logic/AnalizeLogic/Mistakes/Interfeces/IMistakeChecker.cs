using Imsat.Game.DTO;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Logic;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces
{
    interface IMistakeChecker
    {
        MistakeGroup MistakeGroup { get; }
        MistakeType MistakeType { get; }
        string MistakeMessage { get; }
        void CheckMistakes();
    }
}
