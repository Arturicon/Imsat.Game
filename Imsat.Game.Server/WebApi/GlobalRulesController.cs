using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Imsat.Game.Server.WebApi.DTOs;
using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns;
using Imsat.Game.DTO.OrderRules;

namespace Imsat.Game.Server.WebApi
{
    /// <summary>
    /// Глобальная настройка корректности паттернов последоватльностей операций 
    /// </summary>
    [Authorize(Roles = "Admin")]
    [ApiController()]
    [Route("api/model/rules")]
    public class GlobalRulesController : ControllerBase
    {
        [HttpGet("")]
        public ActionResult<OrderRulesDto> Get()
        {
            return new OrderRulesDto
            {
                Version = TrainPatternsCatalog.Version,
                BlockContext = TrainPatternsCatalog.Instance.BlockContext,
                Conditions = TrainPatternsCatalog.Instance.Conditions.ToArray()
            };
        }
        [HttpGet("[action]")]
        public ActionResult<OrderRulesDto> Default()
        {
            return new OrderRulesDto
            {
                Version = TrainPatternsCatalog.Version,
                BlockContext = TrainPatternsCatalog.Default.BlockContext,
                Conditions = TrainPatternsCatalog.Default.Conditions.ToArray()
            };
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("[action]")]
        public ActionResult<OkSetRulesDto> Set(OrderRulesDto rules)
        {
            if (rules.Version != TrainPatternsCatalog.Version)
                throw new Exception("version changed.");
            TrainPatternsCatalog.Initialize(new TrainPatternsCatalog { BlockContext = rules.BlockContext, Conditions = rules.Conditions.ToList() });
            return new OkSetRulesDto{ Version = TrainPatternsCatalog.Version };
        }

    }
}
