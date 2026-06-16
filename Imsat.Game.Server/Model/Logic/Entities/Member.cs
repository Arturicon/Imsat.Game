using Imsat.Game.DTO;
using Imsat.Game.Model.Settings;
//using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Xml.Linq;

namespace Imsat.Game.Model.Entities
{
    public class Member
    {
        static object locker = new object();
        private readonly string _name;
        private XDocument _xDoc;
        public XDocument XDoc => _xDoc;
        public string Name => _name;
        public string Path { get; set; }
        public int Id { get; set; }
        public DateTime LastChange { get; set; }
        public Dictionary<Phase, List<StationSettings>> Settings { get; private set; }

        private Member(string name, XDocument file)
        {
            _name = name;
            _xDoc = file;
            InitOriginSettings();
        }

  

        private void InitOriginSettings()
        {
            Settings = new Dictionary<Phase, List<StationSettings>>
            {
                {Phase.First, new List<StationSettings>  { StationSettings.Factory.Create(_name, StationName.A, Phase.First, StationType.One) } },
                {Phase.Second, new List<StationSettings> { StationSettings.Factory.Create(_name, StationName.A, Phase.Second, StationType.Two) } },
                {Phase.Third, new List<StationSettings>
                {
                    StationSettings.Factory.Create(_name, StationName.A, Phase.Third, StationType.One),
                    StationSettings.Factory.Create(_name, StationName.B, Phase.Third, StationType.One),
                    StationSettings.Factory.Create(_name, StationName.V, Phase.Third, StationType.Two)
                }}
            };
        }

        public void SetInitialDatas(Dictionary<Phase, List<StationSettings>> phaseData)
        {
            foreach (var initDatas in phaseData)
            {
                var stations = Settings[initDatas.Key];
                for (var i = 0; i < stations.Count(); i++)
                {
                    stations[i].InitialData.SetNewData(initDatas.Value[i].InitialData);
                }
            }
        }
        public void SetInitialMarks(Dictionary<Phase, List<StationSettings>> phaseData)
        {
            foreach (var initDatas in phaseData)
            {
                var stations = Settings[initDatas.Key];
                for (var i = 0; i < stations.Count(); i++)
                {
                    stations[i].InitialData.SetNewMarks(initDatas.Value[i].InitialData);
                }
            }
        }
        public static Member GetFromPath(string path)
        {
            if (File.Exists(path))
            {
                try
                {
                    var xDoc = XDocument.Load(path);
                    var name = System.IO.Path.GetFileNameWithoutExtension(path);
                    return new Member($"{name}", xDoc) { Path = path };
                }
                catch { throw; }
            }
            throw new Exception($"path {path} doens't exist");
        }


        public static Member GetFromBytes(string name, byte[] data)
        {
            lock (locker)
            {
                using var ms = new MemoryStream(data);
                var xDoc = XDocument.Load(ms);
                return new Member($"{name}", xDoc);

            }
        }
        public static Member CreateVirtualMember(string name, XDocument document)
        {
            return new Member(name, document);
        }
    }
}
