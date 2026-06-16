using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using System;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    class RankingAspectAcceptingTrains : IRankingAspect
    {
        private readonly ParamReport _paramReport;
        private readonly OperationCatalog _operationCatalog;
        private readonly double _stepLost;

        string IRankingAspect.Name => "Количество поездов принятых на станцию";
        public double MaxScorePenalty { get; }

        public RankingAspectType Type => RankingAspectType.AcceptingTrains;

        public RankingAspectAcceptingTrains(ParamReport paramReport, OperationCatalog operationCatalog, double maxScorePenalty, double stepLost)
        {
            _paramReport = paramReport;
            _operationCatalog = operationCatalog;
            MaxScorePenalty = maxScorePenalty;
            this._stepLost = stepLost;
        }
        double IRankingAspect.GetLostScore()
        {
            var anticipated = _operationCatalog.GetOperations<TrainMarkOperation>().Where(x => x.IsArrival).Count();
            var arriving = (int)_paramReport.GetCalculatedParameter(typeof(ParameterCountArriving)).Value;
            var value = (anticipated - arriving) * _stepLost;
            return Math.Min(value, MaxScorePenalty);
        }
    }
}
