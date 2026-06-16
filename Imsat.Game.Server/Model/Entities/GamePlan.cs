using Imsat.Game.DTO;

namespace Imsat.Game.Server.Model.Entities
{
    public class GamePlan
    {
        public int Id { get; set; }
        public string UserId {  get; set; } //owner
        public string? Name { get; set; }
        public bool Active {  get; set; }
        public bool Archive {  get; set; }
        public bool Deleted {  get; set; }
        public Phase Phase { get; set; }
        public DateTime CreationTime { get; set; }
        public List<GameMember> Members { get; set; } = [];
        public required FileModel Template { get; set; }
    }
    public class GameMember
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string UserId { get; set; } = "";
        public UserModel User { get; set; }
        public required FileModel File { get; set; }
    }
}
