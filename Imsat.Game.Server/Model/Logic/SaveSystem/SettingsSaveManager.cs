using Imsat.Game.Model.Entities;
using Imsat.Game.Model.Serialization;
using Imsat.Game.Model.Serialization.SettingSerialization;
using System;
using System.Collections.Generic;
using System.IO;


namespace Imsat.Game.Model.SaveSystem
{
    internal class SettingsSaveManager //todo save to db
    {

        private readonly string _directoryPath;
        public SettingsSaveManager()
        {
            _directoryPath = Path.Combine(GameModel.SavePath, $"saves");
            Directory.CreateDirectory(_directoryPath);

        }

        public string SerializeSettings(IEnumerable<Member> memberPacks)
        {
            var settingsClrDirector = new SettingsClrDirector(memberPacks);
            var jsonBuilder = new SettingJsonBuilder();
            settingsClrDirector.Build(jsonBuilder);
            return jsonBuilder.Data;
        }

        public IEnumerable<TempInitialDataPack> DeserializeSettings(string jsonString)
        {
            var clrBuilder = new SettingsClrBuilder();
            var jsonDirector = new SettingJsonDirector(jsonString);
            jsonDirector.Build(clrBuilder);
            return clrBuilder.Settings;
        }

        //private string GetFilePath()
        //{
        //    var fileName = $"settings_{DateTime.Now:G}".Replace(':', '-');
        //    return Path.Combine(_directoryPath, $"{fileName}.json");
        //}
    }

}
