using Imsat.Game.Server.Model.DbContexts;
using Imsat.Game.Server.Model.Entities;
using Imsat.Game.Server.Model.GameStorage;
using Imsat.Game.Server.Model.Minio;
using Imsat.Game.Server.WebApi.DTOs;
using Imsat.Web.Keycloak;
using KeyCloak;
using Mapster;
using Mapster.Models;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Imsat.Game.Server.WebApi
{
    /// <summary>
    /// Для создания игрового/тренировочного сценария
    /// </summary>

    [ApiController()]
    [Route("api/[controller]")]
    public class EditorController : ControllerBase
    {
        private readonly IGamePlanRepository _repository;
        private readonly IFileStorageService _fileStorage;
        private readonly IMapper _mapper;

        public EditorController(
            IGamePlanRepository gameStorage,
            IFileStorageService fileStorage,
            IMapper mapper)
        {
            _repository = gameStorage;
            _fileStorage = fileStorage;
            _mapper = mapper;
        }



        /// <summary>
        /// Back door for file getting from wpf, because we dont want auth on wpf
        /// </summary>
        /// <param name="gameId"></param>
        /// <returns></returns>
        [HttpGet("[action]")]
        public async Task<ActionResult> GameFile([FromQuery] Guid fileId)
        {
            var fileResult = await _repository.GetGameFile(fileId);
            if (!fileResult.IsSuccess)
            {
                return BadRequest(fileResult.ErrorMessage);
            }
            string minioId = fileResult.Value.MinioId;
            if (minioId == null)
                return BadRequest("This game doesn't have a template");

            var minioResult = await _repository.GetGameFile(minioId);
            return File(minioResult.Value, "application/octet-stream", fileResult.Value.Name);

        }

        [HttpPut("[action]")]
        public async Task<ActionResult> UpdateGameFile([FromQuery] Guid fileId, [FromForm] IFormFile file)
        {
            using var stream = file.OpenReadStream();
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            ms.Seek(0, SeekOrigin.Begin);
            await _repository.UpdateFileAsync(ms, fileId);
            return Ok();
        }



        [Authorize]
        [HttpPut("[action]")]
        public async Task<ActionResult> ArchiveGame([FromQuery] int gameId)
        {
            var res = await _repository.ArchiveGame(gameId);
            if (!res.IsSuccess)
            {
                return BadRequest(res.ErrorMessage);
            }
            return Ok();
        }

        [Authorize]
        [HttpPost("[action]")]
        public async Task<ActionResult> DeleteGame([FromQuery] int gameId)
        {
            var res = await _repository.DeleteGame(gameId);
            if (!res.IsSuccess)
            {
                return BadRequest(res.ErrorMessage);
            }
            return Ok();
        }

        [Authorize]
        [HttpPut("[action]")]
        public async Task<ActionResult> SetGameAccess([FromQuery] int gameId, [FromQuery] bool active)
        {
            var result = await _repository.SetGameAccess(gameId, active);
            if (!result.IsSuccess)
                return StatusCode(500, result.ErrorMessage);
            return Ok();
        }

        [Authorize]
        [HttpPost("[action]")]
        public async Task<ActionResult<int>> CreateGame([FromForm] CreateGameRequestDto createGameRequest)
        {
            if (!createGameRequest.Members.Any())
                return BadRequest("Не добавленно ни одного участника");
            if (createGameRequest.File is null)
                return BadRequest("Не добавлен файл");
            if (string.IsNullOrEmpty(createGameRequest.Name))
                return BadRequest("Не выбрано имя сценария");

            using var ms = new MemoryStream();
            await createGameRequest.File.CopyToAsync(ms);

            var members = _mapper.Map<IEnumerable<GameMember>>(createGameRequest.Members);
            var result = await _repository.CreateGame(createGameRequest.Name, members.ToList(), createGameRequest.File.FileName,
                ms.ToArray(), createGameRequest.Phase, createGameRequest.OwnerId);
            if (result.IsSuccess)
            {
                return Ok(result.Value);
            }
            return BadRequest(result.ErrorMessage);
        }



        [Authorize]
        [HttpGet("[action]")]
        public async Task<ActionResult> FileLink([FromQuery] int gameId)
        {
            var game = await _repository.GetGame(gameId);
            if (!game.IsSuccess)
                return BadRequest(game.ErrorMessage);
            if (game.Value.Template == null)
                return BadRequest("Game doesn't have file");

            var fileLink = await _fileStorage.GetPresignedUrlAsync(game.Value.Template.MinioId);
            if (fileLink == null)
                return BadRequest("File not found");

            return Ok(new { url = fileLink, name = game.Value.Template.Name });
        }

        //[Authorize]
        //[HttpGet("[action]")]
        //public async Task<ActionResult<IEnumerable<GameDto>>> GetGames([FromQuery] string userId)
        //{
        //    var games = await _repository.GetGames(userId);
        //    if (games.IsSuccess)
        //    {
        //        return Ok(games);
        //    }
        //    return StatusCode(500, games.ErrorMessage);

        //    throw new NotImplementedException();
        //}

        [Authorize(Roles = "Admin")]
        [HttpGet("[action]")]
        public async Task<ActionResult<IEnumerable<GameInfoDto>>> GetGamesInfo([FromQuery] string userId, [FromQuery] bool archiveInclude = false)
        {
            var user = User.IsInRole("Admin");
            var result = await _repository.GetGames(archiveInclude, ownerId: userId);
            if (result.IsSuccess)
            {
                var games = _mapper.Map<IEnumerable<GameInfoDto>>(result.Value).ToList();
                return Ok(games);
            }
            return StatusCode(500, result.ErrorMessage);
        }
        [Authorize]
        [HttpGet("[action]")]
        public async Task<ActionResult<IEnumerable<GameInfoDto>>> GetParticipations([FromQuery] string userId)
        {
            var result = await _repository.GetGames(archiveInclude: false, participationId: userId);
            if (result.IsSuccess)
            {
                var games = _mapper.Map<IEnumerable<GameInfoDto>>(result.Value).ToList();
                return Ok(games);
            }
            return StatusCode(500, result.ErrorMessage);
        }

        [Authorize]
        [HttpGet("[action]")]
        public async Task<ActionResult<GameDto>> GetGame([FromQuery] int gameId)
        {
            var result = await _repository.GetGame(gameId);
            if (result.IsSuccess)
            {
                var game = _mapper.Map<GameDto>(result.Value);
                return Ok(game);
            }
            return StatusCode(500, result.ErrorMessage);
        }

        [Authorize]
        [HttpGet("[action]")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers([FromServices] ProjectKeycloakApi keyCloakApi, [FromQuery] string groups)
        {
            var allGroups = groups.Split('|');
            var users = await keyCloakApi.GetGroupUsers(allGroups);
            if (!users.Any())
                return StatusCode(500);

            //var users = new List<KeyCloak.dto.UserDto>
            //{
            //    new KeyCloak.dto.UserDto("fcb4e571-90ec-413a-a1ed-4264a122d7f8", 00000, "artur-v21", true, true, true, "Григорян","Артур", "artur-v21@mail.ru", null, null, null),
            //    new KeyCloak.dto.UserDto("ab72c0f14e28-f8e1-4b34-b0ab-a2c14e34", 00000, "andru.toff", true, true, true, "Туров","Андрей", "ndru.toff@ya.ru", null, null, null)
            //};

            return Ok(users);
        }


        [HttpGet("[action]")]
        public ActionResult<int> Ping()
        {
            return Ok(new Random().Next(1, 9999));
        }

        [HttpGet("[action]")]
        public async Task<ActionResult> FileTest([FromServices] GamePlanDbContext dbContext)
        {
            var game = await dbContext.Games.Include(x => x.Template).FirstOrDefaultAsync(x => x.Template != null);
            var file = _repository.GetGameFile(game.Template.MinioId);
            return Ok(file);
        }

    }
}
