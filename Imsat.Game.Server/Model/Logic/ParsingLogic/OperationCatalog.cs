using Imsat.Game.DTO;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Imsat.Game.Model.Logic
{
    public class OperationCatalog
    {
        private readonly List<IOperation> _applicabilityOperations = new List<IOperation>();
        private readonly List<IOperation> _nonApplicabilityOperations = new List<IOperation>(); //операции не участвующие в статистике
        private readonly List<IOperation> _defectiveOperations = new List<IOperation>(); //не определенные по привязкам операции

        public void AddOperations(params IOperation[] operations)
        {
            foreach (var operation in operations)
                AddOperation(operation);
        }
        public void AddOperation(IOperation operation)
        {
            if(operation.IsCorrectness)
            {
                switch (operation.Applicability)
                {
                    case OperationApplicability.Applicable:
                        _applicabilityOperations.Add(operation);
                        break;
                    case OperationApplicability.NotApplicable:
                        _nonApplicabilityOperations.Add(operation);
                        break;
                }
            }
            else
            {
                _defectiveOperations.Add(operation);
            }
        }

        public IEnumerable<T> GetDefectiveOperations<T>() where T : IOperation
        {
            return GetOperationBase<T>(_defectiveOperations);
        }

        public IEnumerable<T> GetFromAllOperations<T>() where T : IOperation
        {
            return GetOperationBase<T>(_applicabilityOperations.Union(_nonApplicabilityOperations).Union(_defectiveOperations));
        }
        public IEnumerable<T> GetOperations<T>() where T : IOperation
        {
            return GetOperationBase<T>(_applicabilityOperations);
        }
        public IEnumerable<T> GetNonApplicabilityOperations<T>() where T : IOperation
        {
            return GetOperationBase<T>(_nonApplicabilityOperations);
        }
        private IEnumerable<T> GetOperationBase<T>(IEnumerable<IOperation> col) where T : IOperation
        {
            var list = new List<T>();
            foreach (var operation in col)
            {
                if (operation is T result)
                {
                    list.Add(result);
                }
            }
            return list;
        }
        public IEnumerable<IOperation> GetOperations(OperationType type) 
        {
            var list = new List<IOperation>();
            foreach (var operation in _applicabilityOperations)
            {
                if (operation.Type == type)
                {
                    list.Add(operation);
                }
            }
            return list;
        }
    }
}
