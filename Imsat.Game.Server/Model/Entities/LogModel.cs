namespace Imsat.Game.Server.Model.Entities
{
    public class LogModel
    {
        public int Id { get; set; }
        public string Message {  get; set; }
        public string? Detail {  get; set; }
        public LogLevel LogLevel { get; set; }
        public DateTime CreationTimestampUtc {  get; set; } 
        public int? SessionId { get; set; }
    }
}
