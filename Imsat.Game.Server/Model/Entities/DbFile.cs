namespace Imsat.Game.Server.Model.Entities
{
    public class DbFile
    {
        public int ID { get; set; }
        public string Name { get; set; } = "";
        public long Length {  get; set; }
        public uint Oid { get; set; }
        public string Type { get; set; } = "";
    }
}
