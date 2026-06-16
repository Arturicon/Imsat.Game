using Imsat.Game.DTO;

namespace Imsat.Game.Model.Settings
{
    public class StationSettings
    {      
        public string StationName { get; }
        public InitialData InitialData { get; }
        public SchemeData SchemeData { get; }
        public BuildData BuildData { get; }

        private StationSettings(InitialData initialData, SchemeData schemeData, BuildData buildData, string stationName)
        {
            InitialData = initialData;
            SchemeData = schemeData;
            BuildData = buildData;
            StationName = stationName;
        }

        public void SetNewInitialData(InitialData initialData)
        {
            if(InitialData != null)
            {
                InitialData.SetNewData(initialData);
            }
        }

        public class Factory
        {
            public static StationSettings Create(string member, string stationName, Phase phase, StationType stationType)
            {
                var initialData = InitialData.Factory.Create(member, stationType, stationName, phase);
                var buildData = BuildData.Factory.Create(phase, stationName);
                var schemeData = new SchemeData(stationName);

                return new StationSettings(initialData, schemeData, buildData, stationName);
            }
        }
    }
}
