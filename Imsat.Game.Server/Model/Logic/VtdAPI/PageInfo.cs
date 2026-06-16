using System;
using System.IO;

namespace Imsat.Game.Model.Api
{
    public class PageInfo
    {
        public int Id { get; set; }
        public int ParentId { get; set; }
        public string Name { get; set; }
        public DateTime LastChange { get; set; }
    }
}
