using Imsat.Game.Server.Model;
using Imsat.Game.Server.Model.Entities;
using Imsat.Game.Server.WebApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Imsat.Game.Server.WebApi
{
    public static class DtoMapperExtension
    {
        public static GamePlanDto MapModelToDto(this GamePlan game)
        {
            return new GamePlanDto
            {
                Id = game.Id,
                Name = game.Name,
                CreationTime = game.CreationTime,
                Phase = game.Phase 
            };
        }
        public static IQueryable<GamePlanDto> MapModelsToDto(this IQueryable<GamePlan> games)
        {
            return games.Select(x => x.MapModelToDto());
        }
    }
}
