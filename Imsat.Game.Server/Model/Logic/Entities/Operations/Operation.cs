using System;
using System.Collections.Generic;
using System.Linq;
using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;


 namespace Imsat.Game.Model.Entities.Operations
{
    [Serializable]
    public abstract class Operation : IOperation, IMistakeContainer
    {
        protected TimeSpan? _startTime;
        protected TimeSpan? _endTime;
        protected TimeSpan? _defaultDuration;
        protected RailwayTrack _railwayTrack;
        public TimeSpan? StartTime => _startTime ?? _endTime - _defaultDuration;
        public TimeSpan? EndTime => _endTime ?? _startTime + _defaultDuration;
        public TimeSpan? Duration => EndTime - StartTime;                       
        public bool IsCorrectness => CheckCorrect();
        public RailwayTrack RailwayTrack => _railwayTrack;
        public OperationApplicability Applicability { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }

        private readonly List<IMistake> _mistakes = new List<IMistake>();
        public IEnumerable<IMistake> Mistakes => _mistakes;

        public abstract OperationType Type { get; }

        public void AddMistake(IMistake mistake)
        {
            _mistakes.Add(mistake);
        }
        public void InitData(TimeSpan? startTime, TimeSpan? endTime, RailwayTrack railwayTrack, OperationApplicability applicability)
        {
            this._startTime = startTime;
            this._endTime = endTime;
            this._railwayTrack = railwayTrack;
            this.Applicability = applicability;
        }

        public bool CheckCorrect()
        {
            return (_startTime != null && _endTime != null) 
                || (_defaultDuration != null && (_startTime != null || _endTime != null));
        }

        public bool CheckCrossTime(IOperation op2)
        {
            var con1 = StartTime < op2.StartTime && op2.StartTime < EndTime;
            var con2 = op2.StartTime < EndTime && EndTime < op2.EndTime;
            var con3 = op2.StartTime < StartTime && StartTime < op2.EndTime;
            var con4 = StartTime < op2.EndTime && op2.EndTime < EndTime;
            var con5 = StartTime == op2.StartTime && op2.EndTime == EndTime;
            var conditions = new List<bool> { con1, con2, con3, con4, con5 };
            return conditions.Any(x => x);
        }

        
    }
}
