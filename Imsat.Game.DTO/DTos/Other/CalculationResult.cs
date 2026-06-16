using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace Imsat.Game.DTO
{
    [Serializable]
    public class CalculationResult
    {
        public List<MemberReportDto> MemberReports { get; set; } = new List<MemberReportDto>();
        public List<string> Errors { get; set; } = new List<string>();
        public List<MistakePack> MistakePacks { get; set; } = new List<MistakePack>();


        public void Clear()
        {
            MemberReports.Clear(); 
            Errors.Clear();
        }

        public CalculationResult Clone()
        {
            BinaryFormatter formatter = new BinaryFormatter();
            byte[] bytes;
            using (var ms = new MemoryStream())
            {
                formatter.Serialize(ms, this);
                bytes = ms.ToArray();
            }
            CalculationResult clone = null;
            using (var ms = new MemoryStream(bytes))
            {
                clone = (CalculationResult)formatter.Deserialize(ms);
            }
            return clone;
        }
    }
}
