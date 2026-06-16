using System;
using System.Collections.Generic;
using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;

namespace Imsat.Game.Model.Entities.Operations
{
    public interface IOperation
    {
        bool IsCorrectness { get; }
        string Id { get; set; }
        string Name { get; set; }   
        TimeSpan? StartTime { get; }
        TimeSpan? EndTime { get; }
        TimeSpan? Duration { get; }
        RailwayTrack RailwayTrack { get; }
        OperationApplicability Applicability { get; set; }
        OperationType Type { get;  }
        IEnumerable<IMistake> Mistakes {  get; }
        void InitData(TimeSpan? startTime, TimeSpan? endTime, RailwayTrack railwayTrack, OperationApplicability applicability);
        bool CheckCrossTime(IOperation op2);
    }
}
