using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using System.Collections.Generic;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    class Mistake : IMistake
    {
        private readonly string _description;
        private readonly IEnumerable<string> _ids;
        private readonly string _subject;
        private readonly MistakeType _mistakeType;

        public string Description => _description;
        public IEnumerable<string> Ids => _ids;
        public string Subject => _subject;
        public MistakeType MistakeType => _mistakeType;
        public string TrainNumber { get; set; }
        public MistakeGroup MistakeGroup { get; private set; }

        public Mistake(string description, string subject, MistakeType mistakeType, IEnumerable<string> ids, MistakeGroup mistakeGroup)
        {
            _description = description;
            _ids = ids;
            _subject = subject;
            _mistakeType = mistakeType;
            MistakeGroup = mistakeGroup;
        }
    }
}
