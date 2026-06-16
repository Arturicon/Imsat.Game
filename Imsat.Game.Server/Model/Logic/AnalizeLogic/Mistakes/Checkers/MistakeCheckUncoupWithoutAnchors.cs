using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Entities.Trains;
using Imsat.Game.Model.Extensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Imsat.Game.Model.AnalizeLogic.CheckMistakes
{
    class MistakeCheckUncoupWithoutAnchors : IMistakeChecker
    {
        private readonly TrainCatalog _trainCatalog;
        private readonly List<Type> _uncoplingOperations;
        private readonly List<Type> _beginOperation;

        public string MistakeMessage => MistakeType.GetDescription();
        public MistakeType MistakeType => MistakeType.UncouplingWithoutAnchors;
        public MistakeGroup MistakeGroup => MistakeGroup.Structural;

        public MistakeCheckUncoupWithoutAnchors(TrainCatalog trainCatalog)
        {
            this._trainCatalog = trainCatalog;
            _uncoplingOperations = new List<Type> { typeof(UncouplingOperation), typeof(UncouplingShuntingOperation) };
            _beginOperation = new List<Type> { typeof(ArrivalOperation), typeof(ShuntingWorkOperation) };
        }

        public void CheckMistakes()
        {
            foreach (var train in _trainCatalog.Trains.Where(x => !x.IsStructureCorrectness))
            {
                if (CheckMistake(train))
                {
                    train.AddMistake(new Mistake(MistakeMessage, $"Поезд №{train.Number}", MistakeType, train.GetIds(), MistakeGroup));
                }
            }
        }

        private bool CheckMistake(ITrain train)
        {
            //if (!train.Contains<FixationOperation>())
            //    return false;
            switch (train.TrainType)
            {
                case TrainType.UsualTrain:
                    return CheckUnfasteningOperations(train, 1, 1);
                case TrainType.P1LocoServeTrain:
                    return CheckUnfasteningOperations(train, 1, 1);
                case TrainType.P2ShuntingTrain:
                    return CheckForShuntingTrains(train);
                default: return false;
            }
        }


        private bool CheckForShuntingTrains(ITrain train)
        {
            bool isWaiting = false;
            foreach (var operation in train)
            {
                if (_beginOperation.Contains(operation.GetType()))
                {
                    isWaiting = true;
                }          
                else if (operation is FixationOperation)
                {
                    isWaiting = false;
                }
                else if (operation is DowntimeOperatin || operation is AcceptanceAndDeliveryOperation || operation is TechServiceOperation)
                {
                    isWaiting = false;
                }
                else if (_uncoplingOperations.Contains(operation.GetType()) && isWaiting)
                {
                    return true;
                }
            }
            return false;
        }

        private bool CheckUnfasteningOperations(ITrain train, int distanceFroomBegin, int lookForOperation)
        {
            if(!train.Contains<UncouplingOperation>())
                return false;
            int unfasteningOperationsCount = train.GetOperations<FixationOperation>().Select(x => x.GetSequenceNumber(train)).Where(x => x <= distanceFroomBegin).Count();
            return unfasteningOperationsCount < lookForOperation;
        }
    }
   
}
