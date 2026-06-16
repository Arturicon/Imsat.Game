using Imsat.Game.DTO;
using Imsat.Game.Server.Model.Entities;

namespace Imsat.Game.Server.WebApi.DTOs
{
    public record TrainingTemplateDto(int Id, string Name, DateTime CreatingTime, string? Description, Phase Phase);
    public record TrainingTemplatesRequestDto(Phase? Phase, int Page, int PageSize);
    public record TemplateCreateRequestDto(IFormFile File, string? Description, Phase Phase);
}
