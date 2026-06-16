using System;

namespace Imsat.Game.Model.Api
{
    public class PageData
    {         
        public int Id { get; set; }
        public int ParentId { get; set; }
        public string Name { get; set; }
        public DateTime LastChange { get; set; }
        public byte[] Data { get; set; }
    }
}
