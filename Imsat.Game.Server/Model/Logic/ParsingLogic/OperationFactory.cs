using Imsat.Formats.Udx;
using Imsat.Formats.Udx.ProxiesApi.EntityProxy;
using Imsat.Game.DTO;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Logic;
using Imsat.Game.Model.Settings;
using LinkHandlers = Imsat.Game.Model.Logic.LinkHandlers;

namespace Imsat.Game.Model.ParsingLogic
{
    internal class OperationFactory
    {
        private readonly OperationInitializer _initializer;
        private readonly SchemeData _settings;
        private readonly LinkHandlers.LinkParser _linkParserNonApplicable;
        private readonly LinkHandlers.LinkParser _linkParserApplicable;

        public OperationFactory(SchemeData settings, PageProxy pageProxy, string[] applicablePatterns, string[] nonApplicablePatterns)
        {
            _initializer = new OperationInitializer();
            _settings = settings;
            _linkParserNonApplicable = new LinkHandlers.LinkParser(pageProxy, _settings, nonApplicablePatterns);
            _linkParserApplicable = new LinkHandlers.LinkParser(pageProxy, _settings, applicablePatterns);
        }

        public bool TryCreateOperation(BslDBElementProxy pxElem, out IOperation operation)
        {
            if (!_initializer.TryGreateOperation(pxElem, out operation))
            {
                return false;
            }
            if (_linkParserApplicable.TryParseLinks(pxElem, out Position position1))
            {
                operation.InitData(position1.StartTime, position1.EndTime, position1.RailwayTrack, OperationApplicability.Applicable);
                return true;
            }
            else if (_linkParserNonApplicable.TryParseLinks(pxElem, out Position position2))
            {
                operation.InitData(position2.StartTime, position2.EndTime, position2.RailwayTrack, OperationApplicability.NotApplicable);
                return true;
            }
            operation.Applicability = OperationApplicability.Unknown;
            return true;
        }

       
    }
}
