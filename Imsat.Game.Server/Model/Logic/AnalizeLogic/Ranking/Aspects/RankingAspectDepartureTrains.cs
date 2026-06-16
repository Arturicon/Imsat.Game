using Imsat.Game.DTO;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations;
using Imsat.Game.Model.AnalizeLogic.ParamCalculations.Parameters.First;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using System;
using System.Linq;

namespace Imsat.Game.Model.AnalizeLogic.Ranking.Aspects
{
    class RankingAspectDepartureTrains : IRankingAspect
    {
        private readonly ParamReport _paramReport;
        private readonly OperationCatalog _operationCatalog;
        private readonly double _stepLost;

        string IRankingAspect.Name => "Количество поездов отправленных со станции";
        public RankingAspectType Type => RankingAspectType.DepartureTrains;
        public double MaxScorePenalty { get; }

        public RankingAspectDepartureTrains(ParamReport paramReport, OperationCatalog operationCatalog, double maxScorePenalty, double stepLost)
        {
            _paramReport = paramReport;
            _operationCatalog = operationCatalog;
            MaxScorePenalty = maxScorePenalty;
            this._stepLost = stepLost;
        }
        double IRankingAspect.GetLostScore()
        {
            var anticipated = _operationCatalog.GetOperations<TrainMarkOperation>().Where(x => !x.IsArrival).Count();
            var departures = _paramReport.GetCalculatedParameter(typeof(ParameterCountDeparture)).Value;
            var value = (anticipated - (int)departures) * _stepLost;
            return Math.Min(value, MaxScorePenalty);
        }
    }
}
