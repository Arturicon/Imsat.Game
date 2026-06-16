using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Extensions;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using System;
using System.Collections.Generic;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    class MistakeCheckElementDuration : IMistakeChecker
    {
        private readonly OperationCatalog _operationCatalog;
        private readonly InitialData _elementsSettings;

        public MistakeType MistakeType => MistakeType.WrongDutation;
        public string MistakeMessage => MistakeType.GetDescription();
        public MistakeGroup MistakeGroup => MistakeGroup.Conceptual;

        public MistakeCheckElementDuration(OperationCatalog operationCatalog, InitialData elementsSettings)
        {
            this._operationCatalog = operationCatalog;
            this._elementsSettings = elementsSettings;
        }

        public void CheckMistakes()
        {
            foreach (var setting in _elementsSettings.OperationDuration)
            {
                var operations = _operationCatalog.GetOperations(setting.Key);
                foreach (var operation in operations)
                {
                    if (operation.Duration != TimeSpan.FromMinutes(setting.Value.Value))
                    {
                        ((IMistakeContainer)operation).AddMistake(new Mistake(MistakeMessage, $"Операция - {operation.Name} (id-{operation.Id})", MistakeType, new string[] {operation.Id}, MistakeGroup));
                    }
                }
            }
        }
    }
}
