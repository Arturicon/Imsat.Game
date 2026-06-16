using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns;
using Imsat.Game.Model.Entities.Operations;
using System;
using System.Collections.Generic;

namespace Imsat.Game.Model.Entities.Trains
{
    public interface ITrain: IEnumerable<IOperation>, IMistakeContainer
    {
        string Number { get; }
        TrainType TrainType { get; }
        RailwayTrack RailwayTrack { get; }
        TimeSpan? StartTime { get; }
        TimeSpan? EndTime { get; }
        bool IsStructureCorrectness { get; }
        bool IsCorrect { get; }

        void AddOperation(params IOperation[] operation);
        void AddOperations(IEnumerable<IOperation> operations);
        bool TryGetOperation<T>(out T operation) where T : IOperation;
        bool TryGetOperations(Type type, out IEnumerable<IOperation> operations);
        bool Contains<T>() where T : IOperation;
        IOperation GetOperation(Type type);
        IEnumerable<T> GetOperations<T>() where T : IOperation;
        T GetOperation<T>() where T : IOperation;
        IEnumerable<string> GetIds();
        void CheckPatternMatching(ITrainCorrectnessChecker trainCorrectnessPatterns);
    }
}
