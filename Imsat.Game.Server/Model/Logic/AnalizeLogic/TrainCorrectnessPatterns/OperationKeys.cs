using Imsat.Game.Model.Entities.Operations;
using System;
using System.Collections.Generic;

namespace Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns
{
    static class OperationKeys
    {
        public static readonly IReadOnlyDictionary<Type, string> Keys = new Dictionary<Type, string>()
        {
            {typeof(ArrivalOperation), "a" },
            {typeof(DepartureOperation) , "b" },
            {typeof(FixationOperation) , "c" },
            {typeof(ReduceBrakeOperation) , "d" },
            {typeof(TechServiceOperation) , "e" },
            {typeof(LocoCrewArrivalOperation) , "f" },
            {typeof(ChangingCrewOperation) , "g" },
            {typeof(LocomotiveTechServiceOperation) , "i" },
            {typeof(SnowplowOperation) , "j" },
            {typeof(TechServicePathOperation) , "k" },
            {typeof(TrainMarkOperation) , "l" },
            {typeof(UncouplingOperation) , "m" },
            {typeof(CommercialInspectionOperation) , "n" },
            {typeof(ShuntingWorkOperation) , "o" },
            {typeof(AcceptanceAndDeliveryOperation) , "p" },
            {typeof(UnloadingOperation) , "q" },
            {typeof(LoadingOperation) , "r" },
            {typeof(UncouplingShuntingOperation) , "s" },
            {typeof(DowntimeOperatin) , "t" },
        };
        public static string FromType<T>() where T:Operation
        => Keys[typeof(T)];
    }
}
