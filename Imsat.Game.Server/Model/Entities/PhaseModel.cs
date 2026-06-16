namespace Imsat.Game.Server.Model.Entities
{
    public class PhaseModel
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public int GameId { get; set; }
        public GamePlan Game { get; set; }
        public FileModel? Document {  get; set; }
        public int VtdDirId {  get; set; }
    }
}
