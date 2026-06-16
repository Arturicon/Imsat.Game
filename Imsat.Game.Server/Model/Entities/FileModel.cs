namespace Imsat.Game.Server.Model.Entities
{
    public class FileModel
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public required string MinioId { get; set; }
        public uint? DocumentDataOid { get; set; }
    }
}
