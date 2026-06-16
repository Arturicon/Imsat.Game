using Imsat.Game.Server.Model.DbContexts;
using Imsat.Game.Server.Model.Entities;
using Imsat.Game.Server.Model.GameStorage;
using Imsat.Game.Server.Model.ProxyEkptd;
using Imsat.Game.Server.WebApi.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Drawing.Printing;

namespace Imsat.Game.Server.WebApi
{

    [ApiController()]
    [Route("api/[controller]")]
    public class LogController : ControllerBase
    {
        private readonly LoggingDbContext _dbContext;
        private readonly ILogger<LogController> _logger;

        public LogController(LoggingDbContext dbContext, ILogger<LogController> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        [HttpGet("ekptd_structure_health")]
        public async Task<ActionResult<bool>> EkptdStructureHealth([FromServices] IGamePlanRepository gameStorage)
        {
            //if (gameStorage is VtdGameRepository vtdGameStorage)
            //{
            //    var result = await vtdGameStorage.CheckEKPTDStructureHealth();
            //    return Ok(result);
            //}
            return Ok(true);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("[action]")]
        public LogsDto Logs([FromQuery] int? gameId, [FromQuery] LogLevel? logLevel, [FromQuery] int page, [FromQuery] int pageSize)
        {
            var logs = _dbContext.Logs.AsNoTracking()
                .Where(x => gameId == null || x.SessionId == gameId)
                .Where(x => logLevel == null || x.LogLevel == logLevel);

            var pageLogs = logs.OrderBy(x => x.CreationTimestampUtc).Skip((page - 1) * pageSize).Take(pageSize);
            var dto = new LogsDto(pageLogs, logs.Count());
            return dto;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("[action]")]
        public async Task DeleteAll()
        {
            var logs = new List<LogModel>(_dbContext.Logs);
            foreach (var log in logs)
            {
                _dbContext.Remove(log);
            }
            await _dbContext.SaveChangesAsync();
            _logger.LogInformation("All logs were deleted");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("[action]")]
        public async Task Delete(int id)
        {
            _dbContext.Remove(new LogModel { Id = id });
            await _dbContext.SaveChangesAsync();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("[action]")]
        public async Task DeleteGroup(LogLevel logLevel)
        {
            var logs = _dbContext.Logs.Where(x => x.LogLevel == logLevel);
            _dbContext.RemoveRange(logs);
            await _dbContext.SaveChangesAsync();
        }
    }



    public record class LogsDto(IEnumerable<LogModel> Logs, int totalLogs);
}
