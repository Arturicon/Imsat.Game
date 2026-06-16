namespace Imsat.Game.DTO
{
    public class StationSettingsDto
    {
        public string StationName { get; set; } = "";
        public InitialDataDto InitialData { get; set; } = new InitialDataDto(); 
        public SchemeDataDto SchemeData { get; set; } = new SchemeDataDto();
        public BuildDataDto BuildData { get; set; } = new BuildDataDto();

    }
}
