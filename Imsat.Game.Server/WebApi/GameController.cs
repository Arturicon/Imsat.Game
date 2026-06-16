using Microsoft.AspNetCore.Mvc;
using Imsat.Game.Model;
using Imsat.Game.Model.Settings;
using Imsat.Game.DTO;
using Microsoft.AspNetCore.Authorization;
using Imsat.Game.DTO.Types;
using Imsat.Game.DTO.DTos;
using Imsat.Game.Server.WebApi.DTOs;
using Imsat.Game.DTO.Api;
using Imsat.Game.Server.WebApi.Request_Response;
using Imsat.Game.Server.Services;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using Imsat.Game.DTO.DTos.Settings;
using Imsat.Vtd.NodeJsNative.Stuff;
using Imsat.Game.Server.Model.GameStorage;
using Microsoft.AspNetCore.Mvc.Formatters;

namespace Imsat.Game.Server.WebApi
{
    /// <summary>
    /// Для процесса непосредственно игровой сессии
    /// </summary>

    [ApiController()]
    [Route("api/[controller]")]
    public class GameController : ControllerBase
    {
        private readonly ILogger<GameController> _logger;
        private readonly GameModel _gameModel;
        private readonly JoinMemberService _joinMemberService;
        private readonly IGamePlanRepository _gameStorage;

        public GameController(
            ILogger<GameController> logger,
            GameModel gameModel,
            JoinMemberService joinMemberService,
            IGamePlanRepository gameStorage)
        {
            _logger = logger;
            _gameModel = gameModel;
            _joinMemberService = joinMemberService;
            _gameStorage = gameStorage;
        }







        //[HttpGet("[action]")]
        //public async Task<ActionResult> GetFileFromServer([FromQuery] int pageId)
        //{
        //    var data = await _gameStorage.GetGameFile(pageId.ToString());
        //    if (!data.IsSuccess)
        //        return StatusCode(500, data.ErrorMessage);
        //    return File(data.Value.Data, Application.Xml, data.Value.Name); //todo еще отправлять id листа
        //}


        //[HttpPut("[action]")]
        //public async Task<ActionResult> SaveSchemeToServer([FromQuery] int pageId, [FromForm] IFormFile file)
        //{
        //    using var stream = file.OpenReadStream();
        //    using var ms = new MemoryStream();
        //    await stream.CopyToAsync(ms);
        //    ms.Seek(0, SeekOrigin.Begin);
        //    var result = await _gameStorage.SavePlayerScheme(ms, pageId); //todo
        //    if (!result.IsSuccess)
        //        return StatusCode(500, result.ErrorMessage);
        //    return Ok();
        //}


        //[HttpPost("[action]")]
        //public async Task<ActionResult> InitializeVtd(StartupSettings startupSettings)
        //{
        //    var token = HttpContext.Request.Headers["Authorization"].ToString(); //todo не так 
        //    var res = await _gameModel.InitializeAndAuthorizeVtdApi(startupSettings, token);
        //    _logger.LogWarning("Инициализация VTD: {result}, errors: {errors}", res.IsSuccess, res.ErrorMessage);
        //    if (res)
        //        return Ok(res);
        //    return BadRequest(res.ErrorMessage);
        //}


        [HttpGet("[action]")]
        public ActionResult<IEnumerable<MemberPackDto>> GetMembers(int gameId)
        {
            var members = _gameModel.GetMembers(gameId);
            if (members != null)
                return Ok(members);
            return BadRequest();
        }


        [Authorize(Roles = "Admin")]
        [HttpPost("[action]")]
        public async Task<ActionResult<GameResponse>> CreateGameSession([FromServices] IGamePlanRepository gameStorage, [FromBody] CreateGameSessionRequest2 gameRequest)
        {
            if (_gameModel is null)
            {
                _logger.LogError("_gameModel is null");
                return StatusCode(500);
            }
            var gameDtoResult = await gameStorage.GetGame(gameRequest.GameId);
            if (!gameDtoResult.IsSuccess)
                return BadRequest(gameDtoResult.ErrorMessage);

            return await CreateGameSession(new CreateGameSessionRequest(gameDtoResult.Value.Members.Select(x => (int)x.Id!)));
        }

        //[Authorize(Roles = "Admin")]
        //[HttpPost("[action]")]
        public async Task<ActionResult<GameResponse>> CreateGameSession(CreateGameSessionRequest gameRequest)
        {
            if (_gameModel is null)
            {
                _logger.LogError("_gameModel is null");
                return StatusCode(500);
            }
            var res = await _gameModel.CreateGameSession(gameRequest.PageIds);
            if (!res.IsSuccess)
                return BadRequest(res.ErrorMessage);
            foreach (var failedPage in res.Value.FailedPages)
            {
                _logger.LogError("Игровая сессия {id}. Page {page}. Error: {error}", res.Value.Id, failedPage.pageId, failedPage.error);
            }
            _logger.LogWarning("Игровая сессия {id}. Создание. {result}, errors: {errors}", res.Value.Id, res.IsSuccess, res.ErrorMessage);
            if (res.IsSuccess)
                return Ok(res.Value);
            return BadRequest(res.ErrorMessage);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost("[action]")]
        public async Task<ActionResult<GameResponse>> CreateTrainingGame([FromForm] IFormFile file, [FromForm] string member)
        {
            using var ms = new MemoryStream();
            file.CopyTo(ms);
            var fileData = ms.ToArray();
            var res = await _gameModel.CreateTraingGame(member, fileData);
            _logger.LogWarning("Игровая сессия {id}. Создание тренировочной сессии: {result}, errors: {errors}", res.Value.Id, res.IsSuccess, res.ErrorMessage);
            if (res.IsSuccess)
                return Ok(res.Value);
            return BadRequest(res.ErrorMessage);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("[action]")]
        public async Task<ActionResult<CalculationResult>> CalculationImmediately([FromQuery] int gameId, [FromForm] IFormFile file, [FromForm] string member)
        {
            using var ms = new MemoryStream();
            file.CopyTo(ms);
            var fileData = ms.ToArray();
            var result = await _gameModel.GetCalculationImmediately(gameId, member, fileData);
            _logger.LogWarning("Игровая сессия {id}. Запрос немедленного расчета тренировки: {result}, errors: {errors}", gameId, result.IsSuccess, result.ErrorMessage);
            if (result.IsSuccess)
                return Ok(result.Value);
            return BadRequest(result.ErrorMessage);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost("[action]")]
        public async Task<ActionResult> StartGame([FromQuery] int gameId, [FromBody] SystemSettingsDto settings, [FromQuery] GameMode mode = GameMode.AdminPanel)
        {
            ApiCallResult? res = null;
            switch (mode)
            {
                case GameMode.AdminPanel:
                    res = await _gameModel.StartGameSession(gameId, settings, (gameId) => _gameModel.CalculateGameStatisticsVtd(gameId));
                    break;
                case GameMode.Training:
                    res = await _gameModel.StartGameSession(gameId, settings, (gameId) => _gameModel.CalculateGameStatistics(gameId));
                    break;
                default:
                    BadRequest("Неизвестный mode");
                    break;
            }
            _logger.LogWarning("Игровая сессия {id}. Старт: {result}, {errors}", gameId, res?.IsSuccess, res?.ErrorMessage);
            if (res)
                return Ok();
            return BadRequest(res?.ErrorMessage);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("[action]")]
        public async Task<ActionResult> StartTrainingGame(int gameId, [FromBody] SystemSettingsDto settings)
        {
            var res = await _gameModel.StartGameSession(gameId, settings, (gameId) => _gameModel.CalculateGameStatistics(gameId));
            _logger.LogWarning("Старт игровой сессии {id}: {result}, {errors}", gameId, res.IsSuccess, res.ErrorMessage);
            if (res)
                return Ok();
            return BadRequest(res.ErrorMessage);
        }


        [Authorize(Roles = "Admin")]
        [HttpGet("[action]")]
        public async Task<ActionResult> StopGame(int gameId)
        {
            var res = await _gameModel.StopGameSession(gameId);
            _logger.LogWarning("Остановка игровой сессии {id}: errors: {result}", gameId, res);
            if (res)
                return Ok();
            return NotFound();
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("[action]")]
        public async Task<ActionResult> ResetGame(int gameId)
        {
            var res = await _gameModel.ResetGameSession(gameId);
            _logger.LogWarning("Сброс игровой сессии {id}: errors: {result}", gameId, res);
            if (res)
                return Ok();
            return NotFound();
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("[action]")]
        public async Task<ActionResult> ContinueGame(int gameId)
        {
            var res = await _gameModel.ContinueGameSession(gameId);
            _logger.LogWarning("Возобновление игровой сессии {id}: errors: {result}", gameId, res);
            if (res)
                return Ok();
            return NotFound();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("[action]")]
        public async Task<ActionResult> DeleteGame(int gameId)
        {
            var res = await _gameModel.DeleteGameSession(gameId);
            _logger.LogWarning("Удаление игровой сессии {id}: {result}, errors: {errors}", gameId, res.IsSuccess, res.ErrorMessage);
            if (res)
                return Ok();
            return NotFound(res.ErrorMessage);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("[action]")]
        public async Task<ActionResult> DeleteAllGames()
        {
            var res = await _gameModel.DeleteAllGame();
            _logger.LogWarning("Удаление всех игровых сессий: {result}, errors: {errors}", res.IsSuccess, res.ErrorMessage);
            if (res)
                return Ok();
            return BadRequest(res.ErrorMessage);
        }



        [Authorize(Roles = "Admin")]
        [HttpGet("[action]")]
        public async Task<ActionResult<CalculationResult>> GetCalculationResult(int gameId)
        {
            var res = _gameModel.GetCalculationResult(gameId);
            if (res != null)
                return Ok(res);
            return BadRequest();
        }

        [HttpGet("[action]")]
        public async Task<ActionResult<GamePlayState>> GetGameState(int gameId)
        {
            var res = _gameModel.GetGameState(gameId);
            return Ok(res);
        }


        [HttpGet("[action]")]
        public ActionResult GetFile(int gameId, int memberId)
        {
            var gameSession = _gameModel.GameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null)
                return NotFound();
            var member = gameSession.Members.FirstOrDefault(x => x.Id == memberId);
            if (member == null)
                return NotFound();

            using MemoryStream memoryStream = new MemoryStream();
            member.XDoc.Save(memoryStream);
            var buffer = memoryStream.ToArray();
            return File(buffer, Application.Xml);
        }


        [HttpGet("[action]")]
        public async Task<ActionResult<GamePlayStatus>> GetStatus(int gameId) // check game and player
        {
            var result = await _gameModel.GetGameStatus(gameId);
            if (result.IsSuccess)
            {
                return Ok(result.Value);
            }
            return BadRequest(result.ErrorMessage);
        }

        [HttpPost("[action]")]
        public ActionResult SaveSystemSettings([FromQuery] int gameId, SaveSystemRequest request)
        {
            var res = _gameModel.SetSystemSettings(request.Settings, gameId);
            _logger.LogWarning("Сохранения системных настроек по сессии {id}: {result}", gameId, res);
            if (res)
                return Ok();
            return NotFound();
        }
        [HttpPost("[action]")]
        public async Task<ActionResult> SaveMemberSettings([FromQuery] int gameId, SaveMembersSettingsRequest request)
        {
            var res = await _gameModel.SaveMemberSettings(request.Data, gameId);
            if (res)
                return Ok();
            return NotFound();
        }
        [HttpGet("[action]")]
        public async Task<ActionResult> ClearMembers(int gameId)
        {
            var res = await _gameModel.CleanMembers(gameId);
            if (res)
                return Ok();
            return NotFound();
        }

        [HttpGet("[action]")]
        public async Task<ActionResult<string>> UnloadSettings(int gameId)
        {
            try
            {
                var res = await _gameModel.UnloadSettings(gameId);
                if (res != null)
                    return Ok(res);
                return NotFound();
            }
            catch (Exception ex) //todo how write log?
            {
                return Ok(ex.Message);
            }
        }



        [HttpPost("[action]")]
        public async Task<ActionResult> LoadSettings([FromQuery] int gameId, [FromBody] string jsonString)
        {
            var res = await _gameModel.LoadSettings(jsonString, gameId);
            if (res)
                return Ok();
            return NotFound();
        }

        [HttpGet("[action]")]
        public async Task<ActionResult<IEnumerable<GameSessionDto>>> AvailableGames()
        {
            var games = _gameModel.GameSessions.Where(x => x.GamePlayState != GamePlayState.Completed);
            return Ok(games);
        }

        #region Andrew plugin
        [HttpPost("[action]")]
        public async Task<ActionResult<Guid>> Join(string name, int gameId)
        {
            var result = await _joinMemberService.JoinMember(name, gameId);
            _logger.LogWarning("Попытка присоединения игрока {name} к игровой сессии {gameId}: {result}", name, gameId, result.IsSuccess);
            if (result.IsSuccess)
            {
                return Ok(result.Value);
            }
            else
            {
                return BadRequest(result.ErrorMessage);
            }
        }

        [HttpPost("[action]")]
        public async Task<ActionResult<Guid>> Leave(string name, int gameId)
        {
            var result = await _joinMemberService.MemberLeaveGame(name, gameId);
            _logger.LogWarning("Попытка игрока {name} покинуть игровую сессию {gameId}: {result}", name, gameId, result.IsSuccess);
            if (result.IsSuccess)
            {
                return Ok(Guid.Empty);
            }
            else
            {
                return BadRequest(result.ErrorMessage);
            }
        }


        [HttpGet("[action]")]
        public async Task<ActionResult<GamePlayStatus>> Status(Guid joinKey) // check game and player
        {
            var result = await _joinMemberService.GetGameStatus(joinKey);
            if (result.IsSuccess)
            {
                return Ok(result.Value);
            }
            else { return BadRequest(result.ErrorMessage); }
        }
        #endregion
    }
}
