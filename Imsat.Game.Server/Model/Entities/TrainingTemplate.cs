using Imsat.Game.DTO;

namespace Imsat.Game.Server.Model.Entities
{
    public class TrainingTemplate
    {
        public int Id {  get; set; }
        public Phase Phase { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public uint Oid { get; set; }
        public DateTime CreatingTime { get; set; }
    }

}
