using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Model.AnalizeLogic.CheckMistakes;
using Imsat.Game.Model.AnalizeLogic.Mistakes.Interfeces;
using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Entities.Operations;
using Imsat.Game.Model.Entities.Trains;
using Imsat.Game.Model.Extensions;
using Imsat.Game.Model.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Imsat.Game.Model.AnalizeLogic.Mistakes.Checkers
{
    internal class MistakeCheckLoadingWays : IMistakeChecker
    {
        private readonly InitialData _elementsSettings;
        private readonly TrainCatalog _trainCatalog;

        public MistakeGroup MistakeGroup => MistakeGroup.Conceptual;
        public MistakeType MistakeType => MistakeType.WrongLoadingWays;
        public string MistakeMessage => MistakeType.GetDescription();

        private readonly List<RailwayTrack> _loadingRailwayTracks = new List<RailwayTrack>();
        public MistakeCheckLoadingWays(InitialData elementsSettings, TrainCatalog trainCatalog)
        {
            this._elementsSettings = elementsSettings;
            this._trainCatalog = trainCatalog;

            _loadingRailwayTracks.AddRange(new RailwayTrack[] { RailwayTrack.Factory_1, RailwayTrack.Factory_2, RailwayTrack.Factory_3, RailwayTrack.Factory_4 });
        }
        public void CheckMistakes()
        {
            var marks = _elementsSettings.ArrivalMarks.Union(_elementsSettings.DepartureMarks);
            var checkingTrains = _trainCatalog.Trains.Select(x => x as P2Train)
                .Where(x => x.TrainType == TrainType.P2ShuntingTrain)
                .Where(x => x.Contains<ArrivalOperation>());

            foreach (var train in checkingTrains)
            {
                var marksSetting = marks.FirstOrDefault(x => x.Title == train.Number);
                if (marksSetting == null)
                    continue;

                var expectedLoadingWays = new List<RailwayTrack> { marksSetting.LoadingTrackOne, marksSetting.LoadingTrackTwo };

                foreach (var operation in train)
                {
                    if (!(operation is ShuntingWorkOperation shunting))
                        continue;

                    if (!_loadingRailwayTracks.Contains(shunting.RailwayTrack))
                        continue;

                    if(expectedLoadingWays.Contains(shunting.RailwayTrack))
                    {
                        expectedLoadingWays.Remove(shunting.RailwayTrack);
                    }
                    else
                    {
                        train.AddMistake(new Mistake(MistakeMessage, "", MistakeType, new string[] { shunting.Id }, MistakeGroup));
                    }
                }
            }
        }
    }
}
