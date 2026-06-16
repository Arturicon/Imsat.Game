using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Imsat.Game.WpfPresentation
{
    public class FileMemberHelper
    {
        public static readonly string _directoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "game");
        //public static List<MemberFile> MemberFiles { get; set; } = new List<MemberFile>();

        static FileMemberHelper()
        {
            Directory.CreateDirectory(Path.Combine(_directoryPath));
        }

        static object locker = new object();
        public static void Save(string name, byte[] data)
        {
            //if (MemberFiles.Any(x => x.Id == id))
            //{
            //    var member = MemberFiles.First(x => x.Id == id);
            //    member.Data = data;
            //}
            //else
            //{

            //}
            lock (locker)
            {
                try
                {
                    using MemoryStream ms = new MemoryStream(data);
                    var path = Path.Combine(_directoryPath, $"{name}.udx");
                    XDocument.Load(ms).Save(path);
                }
                catch(Exception ex) 
                {

                }

            }
        }
    }

    public class MemberFile
    {
        public string Name { get; set; }
        public int Id { get; set; }
        public byte[] Data { get; set; }
    }
}
