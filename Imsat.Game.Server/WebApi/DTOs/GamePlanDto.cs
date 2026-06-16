using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Server.Model.Entities;

namespace Imsat.Game.Server.WebApi.DTOs
{
    public class GamePlanDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Phase Phase { get; set; }
        public DateTime CreationTime { get; set; }
        public string CreationTimeFormat => $"{CreationTime:g}";
        public GamePlayStatus PlayStatus { get; set; } = GamePlayStatus.None;
    }    
}
