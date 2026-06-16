using Imsat.Formats.Udx.ProxiesApi.EntityProxy;
using Imsat.Game.DTO;
using Imsat.Game.Model.Entities.Operations;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

[assembly: InternalsVisibleTo("TestProject")]
namespace Imsat.Game.Model.Logic
{
    internal class OperationInitializer
    {
        private readonly IReadOnlyDictionary<string, Func<BslDBElementProxy, IOperation>> _creationPatternOperationList
            = new Dictionary<string, Func<BslDBElementProxy, IOperation>>
        {
            {"http://imsat.spb.ru/db/sutGraph/arrival", CreateArrivalOperation },
            {"http://imsat.spb.ru/db/sutGraph/arrival_wch", CreateArrivalOperation },
            {"http://imsat.spb.ru/db/sutGraph/arrival_gruz", CreateArrivalOperation },
            {"http://imsat.spb.ru/db/sutGraph/departure", CreateDepartureOperation },
            {"http://imsat.spb.ru/db/sutGraph/departure_gruz", CreateDepartureOperation },
            {"http://imsat.spb.ru/db/sutGraph/anchoring", CreateOperation<FixationOperation> },
            {"http://imsat.spb.ru/db/sutGraph/SOT", CreateOperation<ReduceBrakeOperation> },
            {"http://imsat.spb.ru/db/sutGraph/to", CreateTechServiceOperation },
            {"http://imsat.spb.ru/db/sutGraph/brchange", CreateOperation<ChangingCrewOperation> },
            {"http://imsat.spb.ru/db/sutGraph/brappear", CreateLocomotiveCrewOperation },
            {"http://imsat.spb.ru/db/sutGraph/to_loc", CreateLocomotiveService },
            {"http://imsat.spb.ru/db/sutGraph/snowRem", CreateOperation<SnowplowOperation> },
            {"http://imsat.spb.ru/db/sutGraph/techWindow", CreateOperation<TechServicePathOperation> },
            {"http://imsat.spb.ru/db/sutGraph/arrMark", CreateTrainMarkOperation },
            {"http://imsat.spb.ru/db/sutGraph/arrMark_2", CreateTrainMarkOperation },
            //{"http://imsat.spb.ru/db/sutGraph/arrPassMark", CreateTrainMarkOperation },
            {"http://imsat.spb.ru/db/sutGraph/arrGruzMark", CreateTrainMarkOperation },
            {"http://imsat.spb.ru/db/sutGraph/uncoupling", CreateOperation<UncouplingOperation> },
            {"http://imsat.spb.ru/db/sutGraph/kom_osm", CreateOperation<CommercialInspectionOperation> },
            {"http://imsat.spb.ru/db/sutGraph/manevry", CreateShuntingWorkOperation },
            {"http://imsat.spb.ru/db/sutGraph/priem_sdacha", CreateOperation<AcceptanceAndDeliveryOperation> },
            {"http://imsat.spb.ru/db/sutGraph/pogruzka", CreateOperation<LoadingOperation> },
            {"http://imsat.spb.ru/db/sutGraph/vygruzka", CreateOperation<UnloadingOperation> },
            {"http://imsat.spb.ru/db/sutGraph/uncoupling_man", CreateOperation<UncouplingShuntingOperation> },
            {"http://imsat.spb.ru/db/sutGraph/prostoy", CreateOperation<DowntimeOperatin> },
        };


        public bool TryGreateOperation(BslDBElementProxy elementProxy, out IOperation operation)
        {
            if (_creationPatternOperationList.ContainsKey(elementProxy.Uri))
            {
                operation = _creationPatternOperationList[elementProxy.Uri].Invoke(elementProxy);
                return true;
            }
            operation = null;
            return false;
        }

        static private T CreateOperation<T>(BslDBElementProxy elementProxy) where T : Operation, new()
        {
            return new T
            {
                Id = elementProxy.Id.Trim(),
                Name = elementProxy.Description.Trim()
            };
        }

        static private IOperation CreateTechServiceOperation(BslDBElementProxy elementProxy)
        {
            var operation = CreateOperation<TechServiceOperation>(elementProxy);
            operation.TrainNumber = elementProxy._.Value.Trim();
            return operation;
        }

        static private IOperation CreateLocomotiveCrewOperation(BslDBElementProxy elementProxy)
        {
            var operation = CreateOperation<LocoCrewArrivalOperation>(elementProxy);
            operation.Station = elementProxy._.Attribute("stationName").Value.Trim();
            DateTime.TryParse(elementProxy._.Value, out DateTime time);
                operation.ScheduleTime = TimeSpan.FromHours(time.Hour) + TimeSpan.FromMinutes(time.Minute) + TimeSpan.FromSeconds(time.Second);
            return operation;
        }
        static private IOperation CreateArrivalOperation(BslDBElementProxy elementProxy)
        {
            var operation = CreateOperation<ArrivalOperation>(elementProxy);
            switch(elementProxy.Uri)
            {
                case "http://imsat.spb.ru/db/sutGraph/arrival":
                    operation.TrainType = TrainType.UsualTrain;
                    break;
                case "http://imsat.spb.ru/db/sutGraph/arrival_wch":
                    operation.TrainType = TrainType.P1LocoServeTrain;
                    break;
                case "http://imsat.spb.ru/db/sutGraph/arrival_gruz":
                    operation.TrainType = TrainType.P2ShuntingTrain;
                    break;
                default:break;
            }
            operation.TrainNumber = elementProxy._.Value.Trim();
            return operation;
        }

        static private IOperation CreateDepartureOperation(BslDBElementProxy elementProxy)
        {
            var operation = CreateOperation<DepartureOperation>(elementProxy);
            operation.TrainNumber = elementProxy._.Value.Trim();

            if (elementProxy.Uri == "http://imsat.spb.ru/db/sutGraph/departure_gruz")
                operation.TrainType = TrainType.P2ShuntingTrain;
            return operation;
        }

        static private IOperation CreateTrainMarkOperation(BslDBElementProxy elementProxy)
        {
            var operation = CreateOperation<TrainMarkOperation>(elementProxy);
            operation.TrainNumber = elementProxy._.Value.Trim();
            return operation;
        }

        static private IOperation CreateLocomotiveService(BslDBElementProxy elementProxy)
        {
            var operation = CreateOperation<LocomotiveTechServiceOperation>(elementProxy);
            operation.TrainNumber = elementProxy._.Value.Trim();
            return operation;
        }

        static private IOperation CreateShuntingWorkOperation(BslDBElementProxy elementProxy)
        {
            var operation = CreateOperation<ShuntingWorkOperation>(elementProxy);
            operation.TrainNumber = elementProxy._.Value.Trim();
            return operation;
        }
    }
}
