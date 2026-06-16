using Imsat.Game.DTO.OrderRules;
using Imsat.Game.Model.Entities.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns.Conditions
{    
    class PatternCondition : ICorrectnessCondition
    {
        private readonly string _pattern;
        private readonly OrderRuleModel _model;
        private readonly OrderRuleBlockContext _context;

        public PatternCondition(OrderRuleModel model, OrderRuleBlockContext context):this(model.ToRegexPattern(context))
        {
            _model = model;
            _context = context;
        }
        public PatternCondition(string pattern)
        {
            _pattern = pattern;
        }
        public bool CheckCorrectness(IEnumerable<IOperation> operations)
        {
            Regex regex = new Regex(_pattern, RegexOptions.IgnorePatternWhitespace);
            var operationsString = GetKeysOperationString(operations);
            return regex.IsMatch(operationsString);
        }

        private string GetKeysOperationString(IEnumerable<IOperation> operations)
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (var operation in operations)
            {
                stringBuilder.Append(OperationKeys.Keys[operation.GetType()]);
            }
            return stringBuilder.ToString();
        }
    }
}
