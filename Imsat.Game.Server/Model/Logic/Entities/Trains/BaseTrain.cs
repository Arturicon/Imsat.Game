using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns;
using Imsat.Game.Model.Entities.Operations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Imsat.Game.Model.Entities.Trains
{
    public abstract class BaseTrain : ITrain
    {
        protected bool _isPatternMatching;
        public string Number => DefineTrainNumber();
        public abstract TrainType TrainType { get; }
        public RailwayTrack RailwayTrack => _operations.First() != null ? _operations.First().RailwayTrack : RailwayTrack.Default;
        public TimeSpan? StartTime => _operations.First() != null ? _operations.First().EndTime : null;
        public TimeSpan? EndTime => TryGetOperation(out DepartureOperation departure) ? departure.StartTime : _operations.Last().EndTime;
        public bool IsCorrect => DefineTrainCorrectness();
        public abstract bool IsStructureCorrectness { get; }

        protected readonly List<IMistake> _mistakes = new List<IMistake>();
        public IEnumerable<IMistake> Mistakes => _mistakes;

        protected readonly List<IOperation> _operations = new List<IOperation>();

        public string Name => $"Поезд №{Number}";
        public IOperation this[int index]
        {
            get => _operations[index];
            set => _operations[index] = value;
        }

        public void AddMistake(IMistake mistake)
        {
            _mistakes.Add(mistake);
        }
        public void AddOperation(params IOperation[] operation)
        {
            _operations.AddRange(operation);
        }
        public void AddOperations(IEnumerable<IOperation> operations)
        {
            _operations.AddRange(operations);
        }
        public bool Contains<T>() where T : IOperation
        {
            return TryGetOperation(out T _);
        }
        public bool TryGetOperation<T>(out T operation) where T : IOperation
        {
            foreach (var oper in _operations)
            {
                if (oper is T result)
                {
                    operation = result;
                    return true;
                }
            }
            operation = default;
            return false;
        }

        public bool TryGetOperations(Type type, out IEnumerable<IOperation> operations)
        {
            var list = new List<IOperation>();
            foreach (var oper in _operations)
            {
                if (oper.GetType() == type)
                {
                    list.Add(oper);
                }
            }
            operations = list;
            return list.Any();
        }
        public IOperation GetOperation(Type type)
        {
            foreach (var oper in _operations)
            {
                if (oper.GetType() == type)
                {
                    return oper;
                }
            }
            return default;
        }

        public T GetOperation<T>() where T : IOperation
        {
            foreach (var operation in _operations)
            {
                if (operation is T result)
                {
                    return result;
                }
            }
            return default;
        }

        public IEnumerable<T> GetOperations<T>() where T : IOperation
        {
            var list = new List<T>();
            foreach (var operation in _operations)
            {
                if (operation is T result)
                {
                    list.Add(result);
                }
            }
            return list;
        }
        public virtual IEnumerable<string> GetIds()
        {
            var allIds = new List<string>();
            if (_operations.Any())
            {
                var ids = _operations.Select(x => x.Id);
                allIds.AddRange(ids);
            }
            return allIds;
        }

        public void CheckPatternMatching(ITrainCorrectnessChecker trainCorrectnessPatterns)
        {
            _isPatternMatching = trainCorrectnessPatterns.CheckTrainCorrectness(this);
        }
        public IEnumerator<IOperation> GetEnumerator()
        {
            return ((IEnumerable<IOperation>)_operations).GetEnumerator();
        }
        private bool DefineTrainCorrectness()
        {
            return IsStructureCorrectness && !_mistakes.Any();
        }

        protected virtual string DefineTrainNumber()
        {
            return TryGetOperation(out ArrivalOperation arrival) ? arrival.TrainNumber : "0";
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable)_operations).GetEnumerator();
        }

        
    }
}
