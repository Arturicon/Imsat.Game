//using Imsat.Game.DTO;
//using Imsat.Game.Model.Api;
//using Imsat.Game.Server.Model.Entities;
//using Imsat.Game.Server.Model.ProxyEkptd;
//using Imsat.Game.Server.Services;
//using Imsat.Game.Server.Services.Implementation;
//using Imsat.Game.Server.Settings;
//using Imsat.Game.Server.WebApi.DTOs;
//using Imsat.Vtd.NodeJsNative;
//using Imsat.Vtd.NodeJsNative.Model;
//using Imsat.Vtd.NodeJsNative.Stuff;
//using Newtonsoft.Json;
//using System.Collections;
//using System.Text;

//namespace Imsat.Game.Server.Model.GameStorage
//{
//    public class VtdGameRepository : IGamePlanRepository
//    {
//        private readonly WebNodeJsVtdApi _nodeJsVtdApi;
//        private readonly TokenReaderService _tokenReaderService;
//        private readonly CommonSettings _commonSettings;
//        private readonly ILogger<IGamePlanRepository> _logger;

//        private readonly EKPTDBaseStructure _eKPTDBaseStructure;
//        private readonly string _ekptdLogin = "Artur";
//        private readonly string _ekptdPassword = "123qweASD!";

//        public VtdGameRepository(WebNodeJsVtdApi nodeJsVtdApi,
//            TokenReaderService tokenReaderService,
//            CommonSettings commonSettings, 
//            ILogger<IGamePlanRepository> logger, 
//            EKPTDBaseStructureManager eKPTDBaseStructureManager)
//        {
//            _nodeJsVtdApi = nodeJsVtdApi;
//            _tokenReaderService = tokenReaderService;
//            _commonSettings = commonSettings;
//            _logger = logger;

//            var baseStructure = eKPTDBaseStructureManager.GetEKPTDBaseStructure().Result;
//            if (!baseStructure.IsSuccess)
//                throw new Exception(baseStructure.ErrorMessage);
//            _eKPTDBaseStructure = baseStructure.Value;
//        }


//        public async Task<bool> CheckEKPTDStructureHealth()
//        {
//            try
//            {
//                var nodeJsApi = await Authorize(_ekptdLogin, _ekptdPassword);
//                var page = await ProxyEkptdList.GetPageData(nodeJsApi, _eKPTDBaseStructure.UserGame_PageId);
//                return true;
//            }
//            catch(Exception ex)
//            {
//                return false;
//            }
//        }
//        public async Task<ApiCallResult<int>> CreateGame(string gameName, IEnumerable<GameMemberDto> members,
//            string templateName, byte[] templateData, string userId, Phase phase)
//        {
//            var nodeJsApi = await Authorize(_ekptdLogin, _ekptdPassword);
//            if (nodeJsApi is null)
//                return ApiCallResult.CreateError<int>("Ошибка аутентификации в ЕКПТД");

//            var proxyUsersField = ProxyEkptdDirectory.Create(nodeJsApi, _eKPTDBaseStructure.GamesAreaId);
//            var proxyUserDirectory = proxyUsersField.ChildFolders.FirstOrDefault(x => x.Value.Name == userId);
//            if (proxyUserDirectory == null)
//            {
//                proxyUserDirectory = await proxyUsersField.AddNewSubDirectory(userId, NativeObjectType.Shch);
//            }
//            var proxyGameDirectory = await proxyUserDirectory.AddNewSubDirectory(gameName, NativeObjectType.Shch);
//            var proxyMembersDirectory = await proxyGameDirectory.AddNewSubDirectory("Команды", NativeObjectType.Shch);
//            foreach (var member in members)
//            {
//                var proxyMemberDirectory = await proxyMembersDirectory.AddNewSubDirectory(member.User.Username, NativeObjectType.Road);
//                var proxyUserIdFolder = await proxyMemberDirectory.AddNewSubDirectory(member.User.UserId, NativeObjectType.Folder);
//                var templetDocument = await proxyUserIdFolder.AddDocumentAsync("Новый документ");
//                var list = await templetDocument.AddListAsync(member.Name, templateData);
//                member.Id = list.Value;
//            }
//            var noteResult = await Write_UserVsGame_Note(nodeJsApi, proxyGameDirectory.Value.ObjectId, members.Select(x => x.User.UserId));
//            if (!noteResult.IsSuccess)
//            {
//                _logger.LogError("Ошибка записи в таблицу соответствия игр-юзеров");
//                return ApiCallResult.CreateError<int>("Ошибка сохранения");

//            }
//            await CreateGameNote(proxyGameDirectory, gameName, templateName, members, phase);
//            await CreateGameTemplate(proxyGameDirectory, templateName, templateData);
//            return ApiCallResult.CreateSuccess(proxyGameDirectory.Value.ObjectId);
//        }

//        private async Task CreateGameTemplate(ProxyEkptdDirectory gameDirectory, string templateName, byte[] templateData)
//        {
//            var proxyUserIdFolder = await gameDirectory.AddNewSubDirectory("Шаблон", NativeObjectType.Folder);
//            var templetDocument = await proxyUserIdFolder.AddDocumentAsync("Новый документ");
//            var list = await templetDocument.AddListAsync(templateName, templateData);
//        }

//        private async Task CreateGameNote(ProxyEkptdDirectory gameDirectory, string gameName, string templateName,
//            IEnumerable<GameMemberDto> members, Phase phase)
//        {
//            var gameInfo = new GameDto(gameDirectory.Value.ObjectId, gameName, phase, false, DateTime.UtcNow, members, new FileDto(Guid.NewGuid(), "0", templateName,null), false);
//            var json = JsonConvert.SerializeObject(gameInfo);
//            var data = Encoding.UTF8.GetBytes(json);

//            var infoFolder = await gameDirectory.AddNewSubDirectory("Информация", NativeObjectType.Folder);
//            var newDoc = await infoFolder.AddDocumentAsync("Новый документ");
//            await newDoc.AddListAsync("info.json", data, PageType.File);
//        }

//        public async Task<ApiCallResult<List<GameInfoDto>>> GetGameParticipations(string userId)
//        {
//            var nodeJsApi = await Authorize(_ekptdLogin, _ekptdPassword);
//            if (nodeJsApi is null)
//                return ApiCallResult.CreateError<List<GameInfoDto>>("Ошибка аутентификации в ЕКПТД");

//            var userGameInfoResult = await Get_UserVsGame_Note();
//            if (!userGameInfoResult.IsSuccess)
//                return ApiCallResult.CreateError<List<GameInfoDto>>(userGameInfoResult.ErrorMessage);
//            var requiredGamesId = userGameInfoResult.Value
//                .Where(x => string.Equals(x.UserId, userId))
//                .Select(x => x.GameId);
//            var requiredGames = new List<GameInfoDto>();
//            foreach (var gameId in requiredGamesId)
//            {
//                var gameResult = await GetGameInfo(nodeJsApi, gameId);
//                if (!gameResult.IsSuccess)
//                {
//                    _logger.LogWarning($"Юзер {userId} приписан к несуществующей игре ${gameId}");
//                    continue;
//                }
//                if (gameResult.Value.Archive)
//                    continue;
//                requiredGames.Add(gameResult.Value);

//            }
//            return ApiCallResult.CreateSuccess(requiredGames);
//        }

//        public async Task<ApiCallResult<IEnumerable<GameDto>>> GetGames(string userSub)
//        {
//            var nodeJsApi = await Authorize(_ekptdLogin, _ekptdPassword);
//            if (nodeJsApi is null)
//                return ApiCallResult.CreateError<IEnumerable<GameDto>>("Ошибка аутентификации в ЕКПТД");


//            var games = new List<GameDto>();
//            var proxyGamesDir = ProxyEkptdDirectory.Create(nodeJsApi, _eKPTDBaseStructure.GamesAreaId);
//            var proxyRequiredUserDir = proxyGamesDir.ChildFolders.FirstOrDefault(x => x.Value.Name == userSub);
//            if (proxyRequiredUserDir == null)
//                return ApiCallResult.CreateSuccess<IEnumerable<GameDto>>(games);
//            foreach (var gameDir in proxyRequiredUserDir.ChildFolders)
//            {
//                var gameDtoResult = await GetGame(nodeJsApi, gameDir.Value.ObjectId);
//                if (!gameDtoResult.IsSuccess)
//                    continue;
//                games.Add(gameDtoResult.Value);
//            }

//            return ApiCallResult.CreateSuccess<IEnumerable<GameDto>>(games);
//        }
//        public async Task<ApiCallResult<IEnumerable<GameInfoDto>>> GetGamesInfo(string userSub, bool archiveInclude = false)
//        {
//            var nodeJsApi = await Authorize(_ekptdLogin, _ekptdPassword);
//            if (nodeJsApi is null)
//                return ApiCallResult.CreateError<IEnumerable<GameInfoDto>>("Ошибка аутентификации в ЕКПТД");

//            var games = new List<GameInfoDto>();
//            var proxyGamesDir = ProxyEkptdDirectory.Create(nodeJsApi, _eKPTDBaseStructure.GamesAreaId);
//            if (proxyGamesDir is null)
//                return ApiCallResult.CreateError<IEnumerable<GameInfoDto>>($"Директория с id = {_eKPTDBaseStructure.GamesAreaId} не была найдена");
//            var proxyRequiredUserDir = proxyGamesDir.ChildFolders.FirstOrDefault(x => x.Value.Name == userSub);
//            if (proxyRequiredUserDir == null)
//                return ApiCallResult.CreateSuccess<IEnumerable<GameInfoDto>>(games);
//            //var children = proxyRequiredUserDir.ChildFolders.Where(x => x.Value.Deleted == 0).ToArray();
//            foreach (var gameDir in proxyRequiredUserDir.ChildFolders)
//            {
//                var gameDtoResult = await GetGameInfo(nodeJsApi, gameDir.Value.ObjectId);
//                if (!gameDtoResult.IsSuccess)
//                    continue;
//                if (!archiveInclude && gameDtoResult.Value.Archive)
//                    continue;
//                games.Add(gameDtoResult.Value);
//            }

//            return ApiCallResult.CreateSuccess<IEnumerable<GameInfoDto>>(games);
//        }
//        public async Task<ApiCallResult<GameDto>> GetGame(int gameId)
//        {
//            var accessToken = _tokenReaderService.GetAccessToken();
//            var nodeJsApi = await Authorize(_ekptdLogin, _ekptdPassword);
//            if (nodeJsApi is null)
//                return ApiCallResult.CreateError<GameDto>("Ошибка аутентификации в ЕКПТД");
//            return await GetGame(nodeJsApi, gameId);
//        }

//        public async Task<ApiCallResult> ArchiveGame(int gameId)
//        {
//            var accessToken = _tokenReaderService.GetAccessToken();
//            var nodeJsApi = await Authorize(_ekptdLogin, _ekptdPassword);
//            if (nodeJsApi is null)
//                return ApiCallResult.CreateError<GameDto>("Ошибка аутентификации в ЕКПТД");
//            var info = await GetGame(nodeJsApi, gameId);
//            var modifiedGame = info.Value with { Archive = true };
//            var res = await SaveGameNote(modifiedGame);
//            if (!res.IsSuccess)
//                return ApiCallResult.CreateError(res.ErrorMessage);
//            return ApiCallResult.CreateSuccess();    
//        }
//        private async Task<ApiCallResult<GameInfoDto>> GetGameInfo(NodeJsNativeVtdApi nodeJsApi, int gameId)
//        {
//            try
//            {
//                var json = await GetGameNoteJson(nodeJsApi, gameId);
//                var gameInfo = JsonConvert.DeserializeObject<GameInfoDto>(json);
//                return gameInfo != null ? ApiCallResult.CreateSuccess(gameInfo) :
//                    ApiCallResult.CreateError<GameInfoDto>("Не удалось прочесть информацию по игре");
//            }
//            catch (Exception ex)
//            {
//                return ApiCallResult.CreateError<GameInfoDto>(ex.Message);
//            }
//        }
//        private async Task<ApiCallResult<GameDto>> GetGame(NodeJsNativeVtdApi nodeJsApi, int gameId)
//        {
//            try
//            {
//                var json = await GetGameNoteJson(nodeJsApi, gameId);
//                var gameDto = JsonConvert.DeserializeObject<GameDto>(json);
//                return gameDto != null ? ApiCallResult.CreateSuccess(gameDto) :
//                    ApiCallResult.CreateError<GameDto>("Не удалось прочесть информацию по игре");
//            }
//            catch (Exception ex)
//            {
//                return ApiCallResult.CreateError<GameDto>(ex.Message);
//            }
//        }

//        private async Task<string> GetGameNoteJson(NodeJsNativeVtdApi nodeJsApi, int gameId)
//        {
//            var page = await GetGameNote(nodeJsApi, gameId);
//            if (page is null) throw new Exception("Can't get PageData");
//            var json = Encoding.UTF8.GetString(page.Data);
//            return json;
//        }

//        private async Task<PageData?> GetGameNote(NodeJsNativeVtdApi nodeJsApi, int gameId)
//        {
//            var gameDir = ProxyEkptdDirectory.Create(nodeJsApi, gameId);
//            var infoDir = gameDir.ChildFolders.First(_ => _.Value.Name == "Информация");
//            var docs = await infoDir.GetDocuments(Vtd.NodeJsNative.DocumentState.Working);
//            var pageInfo = docs.First().GetLists().Result.First();
//            var page = await ProxyEkptdList.GetPageData(nodeJsApi, pageInfo.Value.ObjectId);
//            return page;
//        }



//        public async Task<ApiCallResult<IEnumerable<UserVsGameDto>>> Get_UserVsGame_Note()
//        {
//            var nodeJsApi = await Authorize(_ekptdLogin, _ekptdPassword);
//            if (nodeJsApi is null)
//                return ApiCallResult.CreateError<IEnumerable<UserVsGameDto>>("Ошибка аутентификации в ЕКПТД");
//            var page = await ProxyEkptdList.GetPageData(nodeJsApi, _eKPTDBaseStructure.UserGame_PageId);
//            if (page is null)
//                return ApiCallResult.CreateError<IEnumerable<UserVsGameDto>>("Can't get page data");
//            var json = Encoding.UTF8.GetString(page.Data);
//            var data = JsonConvert.DeserializeObject<IEnumerable<UserVsGameDto>>(json) ?? new List<UserVsGameDto>();

//            return ApiCallResult.CreateSuccess(data);
//        }

//        /// <summary>
//        /// Записать данные в таблицу сопоставления участников и игр в бд, чтобы понимать кто в какой игре участвует
//        /// </summary>
//        public async Task<ApiCallResult> Write_UserVsGame_Note(NodeJsNativeVtdApi nodeJsApi, int gameId, IEnumerable<string> usersId)
//        {
//            var userGameNoteResult = await Get_UserVsGame_Note();
//            if (!userGameNoteResult.IsSuccess)
//                return ApiCallResult.CreateError(userGameNoteResult.ErrorMessage);

//            var userV0GameNote = new List<UserVsGameDto>(userGameNoteResult.Value);
//            foreach (var userId in usersId)
//            {
//                userV0GameNote.Add(new UserVsGameDto(gameId, userId));
//            }


//            return await WriteUserVsGame(nodeJsApi, userV0GameNote);
//        }

//        private async Task<ApiCallResult> WriteUserVsGame(NodeJsNativeVtdApi nodeJsApi, IEnumerable<UserVsGameDto> userV0GameNote)
//        {
//            var page = await ProxyEkptdList.GetPageData(nodeJsApi, _eKPTDBaseStructure!.UserGame_PageId);
//            if (page is null)
//                return ApiCallResult.CreateError("Can't get page data");
//            var modifiedJson = JsonConvert.SerializeObject(userV0GameNote);
//            var modifiedData = Encoding.UTF8.GetBytes(modifiedJson);
//            using var ms = new MemoryStream(modifiedData);
//            ms.Seek(0, SeekOrigin.Begin);
//            return await ProxyEkptdList.ChangeListAsync(nodeJsApi, _eKPTDBaseStructure.UserGame_PageId, _eKPTDBaseStructure.UserGame_DocId, page.Name, ms, PageType.File);
//        }

//        public async Task<ApiCallResult> SavePlayerScheme(Stream stream, int pageId)
//        {
//            var nodeJsApi = await Authorize(_ekptdLogin, _ekptdPassword);
//            if (nodeJsApi is null)
//                return ApiCallResult.CreateError<IEnumerable<UserVsGameDto>>("Ошибка аутентификации в ЕКПТД");
//            var pageInfo = await ProxyEkptdList.GetPageInfo(nodeJsApi, pageId);
//            if (pageInfo is null)
//                return ApiCallResult.CreateError($"Лист с id {pageId} не найден ");

//            return await ProxyEkptdList.ChangeListAsync(nodeJsApi, pageId, pageInfo.ParentId, pageInfo.Name, stream, PageType.Ungred);
//        }

//        public async Task<ApiCallResult<PageData>> GetGameFile(string fileId)
//        {
//            var nodeJsApi = await Authorize(_ekptdLogin, _ekptdPassword);
//            if (nodeJsApi is null)
//                return ApiCallResult.CreateError<PageData>("Ошибка аутентификации в ЕКПТД");
//            var page = await ProxyEkptdList.GetPageData(nodeJsApi, Convert.ToInt32(fileId));
//            if (page is null)
//                return ApiCallResult.CreateError<PageData>($"Лист с id={fileId} не найден");
//            return ApiCallResult.CreateSuccess(page);
//        }


//        public async Task<ApiCallResult> DeleteGame(int gameId)
//        {
//            var nodeJsApi = await Authorize( _ekptdLogin, _ekptdPassword);
//            if (nodeJsApi is null)
//                return ApiCallResult.CreateError<PageData>("Ошибка аутентификации в ЕКПТД");

//            var userGameNoteResult = await Get_UserVsGame_Note();
//            if (!userGameNoteResult.IsSuccess)
//                return ApiCallResult.CreateError("Не удалось получить информацию о пользователях/играх");
//            var newUserGameNote = userGameNoteResult.Value.Where(x => x.GameId != gameId);
//            var deleteRes = await WriteUserVsGame(nodeJsApi, newUserGameNote);
//            if (!deleteRes.IsSuccess)
//                return ApiCallResult.CreateError("Не удалось удалить информацию о пользователях/играх");
//            var proxyGameDir = ProxyEkptdDirectory.Create(nodeJsApi, gameId);
//            return await proxyGameDir.Delete();
//        }

//        private async Task<NodeJsNativeVtdApi?> Authorize(string login, string password)
//        {
//            var nodeJsApi = await _nodeJsVtdApi.Connect(_commonSettings.VtdAddress, _commonSettings.VtdPort, _commonSettings.DbSchema);
//            //var loginResult = await _nodeJsVtdApi.Login(accessToken);
//            var loginResult = await _nodeJsVtdApi.Authorize(login, password); //todo change to accessToken
//            if (loginResult)
//                return nodeJsApi;
//            return null;
//        }
//        private async Task<ApiCallResult> SaveGameNote(GameDto gameDto)
//        {
//            var nodeJsApi = await Authorize(_ekptdLogin, _ekptdPassword);
//            if (nodeJsApi is null)
//                return ApiCallResult.CreateError("Ошибка аутентификации в ЕКПТД");

//            var gameNotePage = await GetGameNote(nodeJsApi, gameDto.Id);
//            if (gameNotePage is null) throw new Exception("Can't get PageData");
//            var json = JsonConvert.SerializeObject(gameDto);
//            var data = Encoding.UTF8.GetBytes(json);
//            if (data is null)
//                throw new Exception("can't save game note");
//            using var ms = new MemoryStream(data);
//            return await ProxyEkptdList.ChangeListAsync(nodeJsApi, gameNotePage.Id, gameNotePage.ParentId, gameNotePage.Name, ms, PageType.File);
//        }
//        public Task<ApiCallResult> SetGameAccess(int gameId, bool access)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<ApiCallResult<int>> CreateGame(string name, IEnumerable<GameMember> members, string templateName, byte[] templateData, Phase phase)
//        {
//            throw new NotImplementedException();
//        }

//        Task<ApiCallResult<GamePlan>> IGamePlanRepository.GetGame(int gameId)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<ApiCallResult<List<GamePlan>>> GetGames(string userId, bool archiveInclude)
//        {
//            throw new NotImplementedException();
//        }

//        Task<ApiCallResult<Stream>> IGamePlanRepository.GetGameFile(string fileId)
//        {
//            throw new NotImplementedException();
//        }
//    }
//}

