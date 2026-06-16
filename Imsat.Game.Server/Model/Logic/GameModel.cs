using Imsat.Game.Model.Entities;
using Imsat.Game.Model.ReportBuilders;
using Imsat.Game.Model.SaveSystem;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Imsat.Game.Model.Extensions;
using Imsat.Game.Model.Comparers;
using Imsat.Game.Model.Settings;
using Imsat.Game.Model.Api;
using Imsat.Vtd.NodeJsNative.Stuff;
using Imsat.Game.Model.Api.Impl;
using Imsat.Api.NodejsSqlProxy;
using Imsat.Game.DTO;
using Imsat.Game.DTO.Types;
using Imsat.Game.DTO.DTos;
using System.Collections;
using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns;
using Imsat.Game.DTO.Api;
using System.Drawing.Drawing2D;


namespace Imsat.Game.Model
{
    //todo разделить этот god класс на много классов
    public class GameModel
    {
        private readonly ReportBuilder _reportBuilder;
        private readonly SettingsSaveManager _settingsSaveManager;

        private readonly List<GameSession> _gameSessions = new List<GameSession>();
        private readonly ILogger<GameModel> _logger;

        public static string SavePath { get; private set; } //??
        public event Action<int> DeletedSessionEvent;
        public IEnumerable<GameSession> GameSessions => _gameSessions;

        static GameModel() //todo deal with it
        {
            SavePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Imsat\CZTGame\");
            Directory.CreateDirectory(SavePath);
        }
        public GameModel(ILogger<GameModel> logger)
        {
            _settingsSaveManager = new SettingsSaveManager();
            _reportBuilder = new ReportBuilder();
            _logger = logger;
        }
        #region game control

        public async Task<ApiCallResult<GameResponse>> CreateGameSession(IEnumerable<int> pageIds)
        {
            var lastId = _gameSessions.Any() ? _gameSessions.Select(x => x.Id).Max() : 0;
            var gameSession = new GameSession(++lastId);
            _gameSessions.Add(gameSession);
            var failedPages = new List<(int, string)>();
            var successMembers = new List<MemberInfoDto>();
            foreach (var pageId in pageIds)
            {
                var memberResult = await CreateMemberByVtd(pageId, gameSession.Id);
                if (!memberResult.IsSuccess)
                {
                    failedPages.Add((pageId, memberResult.ErrorMessage));
                    continue;
                }
                if (gameSession.Members.Any(x => x.Name == memberResult.Value.Name))
                {
                    failedPages.Add((pageId, $"Повторяющееся название команды: {memberResult.Value.Name}"));
                    continue;
                }

                var result = AddMember(memberResult.Value, gameSession.Id);
                if (!result.IsSuccess)
                {
                    failedPages.Add((pageId, result.ErrorMessage));
                    continue;
                }
                successMembers.Add(new MemberInfoDto { Name = memberResult.Value.Name, Id = memberResult.Value.Id, Data = memberResult.Value.XDoc.ToByteArray() });

            }
            if (failedPages.Count == pageIds.Count())
            {
                _logger.LogWarning(string.Join(", ", failedPages.Select(t => $"{t.Item1}: {t.Item2}")));
                return ApiCallResult.CreateError<GameResponse>("Ни один лист загрузить не удалось");
            }
            gameSession.UpdateCalculationTimer.ElapsedEvent += async (s, e) => await CalculateGameStatisticsVtd(gameSession.Id);
            return ApiCallResult.CreateSuccess(new GameResponse { Id = gameSession.Id, FailedPages = failedPages, Members = successMembers });
        }

        public async Task<ApiCallResult<GameResponse>> CreateTraingGame(string memberName, byte[] data)
        {
            var lastId = _gameSessions.Any() ? _gameSessions.Select(x => x.Id).Max() : 0;
            var gameSession = new GameSession(++lastId);
            _gameSessions.Add(gameSession);
            var successMembers = new List<MemberInfoDto>();
            var member = CreateMemberByBytes(memberName, data, gameSession.Id);
            var result = AddMember(member.Value, gameSession.Id);
            if (result.IsSuccess)
                successMembers.Add(new MemberInfoDto { Name = member.Value.Name, Id = member.Value.Id, Data = member.Value.XDoc.ToByteArray() });
            //gameSession.UpdateCalculationTimer.ElapsedEvent += async (s, e) => await CalculateGameStatistics(gameSession.Id);
            return ApiCallResult.CreateSuccess(new GameResponse { Id = gameSession.Id, Members = successMembers });
        }

        public async Task<ApiCallResult<CalculationResult>> GetCalculationImmediately(int gameId, string memberName, byte[] data)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null)
                return ApiCallResult.CreateError<CalculationResult>($"Игра с id: {gameId} не была найдена");
            if (gameSession.GamePlayState != GamePlayState.Play)
                return ApiCallResult.CreateError<CalculationResult>("Расчет невозможен пока игра не запущена");
            var member = CreateMemberByBytes(memberName, data, gameSession.Id);
            AddMember(member.Value, gameSession.Id);
            await CalculateGameStatistics(gameSession.Id);
            var result = GetCalculationResult(gameSession.Id);
            if (result is null)
                return ApiCallResult.CreateError<CalculationResult>("Ошибка в расчете");
            return ApiCallResult.CreateSuccess(result);
        }



        public async Task<ApiCallResult> StartGameSession(int gameId, SystemSettingsDto settings, Func<int, Task<bool>> calcMethod)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null)
                return ApiCallResult.CreateError($"Игра с id: {gameId} не была найдена");
            else if (gameSession.GamePlayState == GamePlayState.Completed)
                return ApiCallResult.CreateError("Невозможно начать завершенную игру");
            else if (!gameSession.Members.Any())
                return ApiCallResult.CreateError("Не удалось загрузить ни одного участника");

            SetSystemSettings(settings, gameSession.Id);
            gameSession.Start();
            var calculationResult = await calcMethod(gameId); //await CalculateGameStatisticsVtd(gameId);
            if (!calculationResult)
                return ApiCallResult.CreateError("Произошла ошибка в расчетах");
            return ApiCallResult.CreateSuccess();

        }
        public async Task<bool> StopGameSession(int gameId)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null || gameSession.GamePlayState == GamePlayState.Completed)
                return false;
            gameSession.UpdateCalculationTimer.SetUpdateTimer(false);
            gameSession.ServerGameTimer.Stop();
            gameSession.GamePlayState = GamePlayState.Pause;
            return true;
        }
        public async Task<bool> ContinueGameSession(int gameId)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null || gameSession.GamePlayState == GamePlayState.Completed)
                return false;
            gameSession.UpdateCalculationTimer.SetUpdateTimer(true);
            gameSession.ServerGameTimer.Start();
            gameSession.GamePlayState = GamePlayState.Play;
            return true;
        }
        public async Task<bool> ResetGameSession(int gameId)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null) return false;
            gameSession.UpdateCalculationTimer.SetUpdateTimer(false);
            gameSession.ServerGameTimer.Stop();
            gameSession.ServerGameTimer.Reset();
            gameSession.GamePlayState = GamePlayState.None;
            return true;
        }
        public async Task<ApiCallResult> DeleteGameSession(int gameId)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null) return ApiCallResult.CreateError($"Игра {gameId} не найдена");
            gameSession.UpdateCalculationTimer.SetUpdateTimer(false);
            if (gameSession.ServerGameTimer != null)
                gameSession.ServerGameTimer.Stop();
            gameSession.GamePlayState = GamePlayState.None;
            _gameSessions.Remove(gameSession);
            DeletedSessionEvent?.Invoke(gameId);
            return ApiCallResult.CreateSuccess();
        }
        public async Task<ApiCallResult> DeleteAllGame()
        {
            foreach (var gameSession in _gameSessions)
            {
                gameSession.UpdateCalculationTimer.SetUpdateTimer(false);
                if (gameSession.ServerGameTimer != null)
                    gameSession.ServerGameTimer.Stop();
                gameSession.GamePlayState = GamePlayState.None;
            }
            _gameSessions.Clear();
            return ApiCallResult.CreateSuccess();
        }
        public GamePlayState GetGameState(int gameId)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null) return GamePlayState.None;
            return gameSession.GamePlayState;
        }

        public async Task<ApiCallResult<GamePlayStatus>> GetGameStatus(int gameid)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameid);
            if (gameSession == null)
                return ApiCallResult.CreateError<GamePlayStatus>("игра не найдена");
            var status = new GamePlayStatus
            {
                State = gameSession.GamePlayState,
                BeginUtc = gameSession.TimeStartUtc,
                Duration = gameSession.ServerGameTimer.Duration,
                Elapsed = gameSession.ServerGameTimer.TimeElapsed,
                Countdown = gameSession.ServerGameTimer.TimeLeft
            };
            return ApiCallResult.CreateSuccess(status);
        }
        #endregion


        public bool SetSystemSettings(SystemSettingsDto systemSettings, int gameId)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null || gameSession.GamePlayState == GamePlayState.Completed)
                return false;
            gameSession.SystemSettings.CopyProperties(systemSettings);
            return true;
        }
        public CalculationResult? GetCalculationResult(int gameId)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null || gameSession.GamePlayState == GamePlayState.Completed)
                return null;
            return gameSession.GetCalculationResult();
        }


        public async Task<bool> CalculateGameStatisticsVtd(int gameId)
        {
            var changedFiles = await UpdateDataFromVtd(gameId);
            var result = await CalculateGameStatistics(gameId);
            if (!result)
                return false;

            //для обновления файлов на клиенте, что подсвечивать элементы в ангриде
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null) return false;
            foreach (var member in gameSession.Members)
            {
                if (changedFiles.Contains(member.Id))
                {
                    var reportDto = gameSession.Result.MemberReports.First(x => x.MemberName == member.Name);
                    reportDto.HasChanged = true;
                    reportDto.Data = member.XDoc.ToByteArray();
                }
            }
            return true;
        }

        public async Task<bool> CalculateGameStatistics(int gameId)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null || gameSession.GamePlayState == GamePlayState.Completed)
                return false;
            if (gameSession.Members.Count() > 0)

                _logger.LogWarning($"{gameSession.Members.Select(x => x.Id.ToString()).Aggregate((x, y) => x + "," + y)}");
            gameSession.ExecuteThreadSafe(async () =>
            {
                gameSession.Result.Clear();
                foreach (var member in gameSession.Members)
                {
                    try
                    {
                        var pageIndex = (int)gameSession.SystemSettings.CurrentRound;
                        var report = _reportBuilder.CreateReport(member, gameSession.SystemSettings.ParamStandardSetting,
                            gameSession.SystemSettings.CurrentPhase, pageIndex, gameSession.TrainPatternsCatalog);
                        if (report != null)
                        {
                            var reportDto = report.ToMemberReportDto();
                            gameSession.Result.MemberReports.Add(reportDto);

                        }
                        else
                        {
                            _logger.LogWarning($"report {member.Name} == null");
                        }
                    }
                    catch (Exception ex)
                    {
                        var error = $"Не удалось создать отчет для {member.Name}: {ex.Message}\n";
                        gameSession.Result.Errors.Add(error);
                        _logger.LogWarning(error);
                    }
                }
                gameSession.Result.MemberReports = gameSession.Result.MemberReports.OrderBy(x => x.MemberName).ToList();
                gameSession.SetVideoMistake();
            });
            return true;
        }


        private async Task<IEnumerable<int>> UpdateDataFromVtd(int gameId)
        {
            var changedMembers = await GetChangedFiles(gameId);
            foreach (var memberId in changedMembers)
            {
                var member = await CreateMemberByVtd(memberId, gameId);
                AddMember(member.Value, gameId);
            }
            return changedMembers;
        }

        private async Task<IEnumerable<int>> GetChangedFiles(int gameId)
        {
            var changed = new List<int>();
            var members = _gameSessions.First(x => x.Id == gameId).Members;
            foreach (var member in members)
            {
                if (member.Id == default)
                    continue;
                var pageInfo = await VtdApi.Current.GetPageInfo(member.Id);
                if (pageInfo.LastChange != member.LastChange)
                {
                    changed.Add(member.Id);
                }
            }
            return changed;
        }
        public IEnumerable<MemberPackDto> GetMembers(int gameId)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null) return new List<MemberPackDto>();
            return gameSession.Members
                .OrderBy(x => x.Name, new MemberComparer())
                .Select(x => x.ToMemberPackDto(gameSession.SystemSettings.CurrentPhase));
        }

        public ApiCallResult<Member> CreateMemberByBytes(string name, byte[] data, int gameId)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null)
                return ApiCallResult.CreateError<Member>($"Игра не найдена");
            var memberPack = Member.GetFromBytes(name, data);
            return ApiCallResult.CreateSuccess(memberPack);
        }

        public async Task<ApiCallResult<Member>> CreateMemberByVtd(int pageId, int gameId)
        {
            try
            {
                var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
                if (gameSession == null) return ApiCallResult.CreateError<Member>($"Игра не найдена");
                var pageData = await VtdApi.Current.GetPage(pageId);
                if (pageData == null)
                {
                    var message = $"Документа с id-{pageId} не было найдено";
                    _logger.LogWarning(message);
                    return ApiCallResult.CreateError<Member>(message);
                }
                var memberPack = Member.GetFromBytes(pageData.Name, pageData.Data);
                memberPack.Id = pageId;
                memberPack.LastChange = pageData.LastChange;
                return ApiCallResult.CreateSuccess(memberPack);
            }
            catch (Exception ex)
            {
                return ApiCallResult.CreateError<Member>($"Команда {pageId}. error: {ex.Message}");
            }
        }

        public ApiCallResult AddMember(Member memberPack, int gameId)
        {
            if (memberPack == null)
            {
                _logger.LogWarning("gameId: {gameId}. memberPack == null", gameId);
                return ApiCallResult.CreateError("Не удалось создать member");
            }
            try
            {
                var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
                if (gameSession == null) return ApiCallResult.CreateError($"Игра не найдена");

                if (!gameSession.Members.Any(x => x.Name == memberPack.Name))
                {
                    gameSession.Members.Add(memberPack);
                }
                else
                {
                    var oldMember = gameSession.Members.First(x => x.Name == memberPack.Name);
                    gameSession.Members.Remove(oldMember);
                    gameSession.Members.Add(memberPack);
                    memberPack.SetInitialDatas(oldMember.Settings);
                }
                return ApiCallResult.CreateSuccess();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex.ToString());
                return ApiCallResult.CreateError("Не удалось создать member");
            }

        }

        public async Task<bool> CleanMembers(int gameId)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null) return false;
            gameSession.Members.Clear();
            return true;
        }
        public async Task<bool> SaveMemberSettings(IEnumerable<InitialDataDto> data, int gameId)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null || gameSession.GamePlayState == GamePlayState.Completed)
                return false;
            foreach (var member in gameSession.Members)
            {
                var membersData = data.Where(x => x.Member == member.Name);
                foreach (var memberData in membersData)
                {
                    var stationSettings = member.Settings[gameSession.SystemSettings.CurrentPhase].First(x => x.StationName == memberData.Station);
                    stationSettings.SetNewInitialData(memberData.ToInitialData(gameSession.SystemSettings.CurrentPhase));
                }
            }
            return true;
        }
        public async Task<string> UnloadSettings(int gameId)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null) return null;
            var json = _settingsSaveManager.SerializeSettings(gameSession.Members);
            return json;
        }
        public async Task<bool> LoadSettings(string jsonString, int gameId)
        {
            var gameSession = _gameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null) return false;
            var memeberSettings = _settingsSaveManager.DeserializeSettings(jsonString);
            foreach (var setting in memeberSettings)
            {
                if (!gameSession.Members.Any(x => x.Name == setting.Member))
                    continue;

                var member = gameSession.Members.First(x => x.Name == setting.Member);
                foreach (var phaseSetting in setting.InitialDatas)
                {
                    var currentStationSettings = member.Settings[phaseSetting.Key];
                    foreach (var loadedInitData in phaseSetting.Value)
                    {
                        var currentStationSetting = currentStationSettings.FirstOrDefault(x => x.StationName == loadedInitData.Station);
                        if (currentStationSetting != null)
                            currentStationSetting.SetNewInitialData(loadedInitData);
                    }
                }
            }
            return true;
        }

        public async Task<ApiCallResult> InitializeAndAuthorizeVtdApi(StartupSettings startupSettings, string accessToken)
        {
            try
            {
                var api = new NodeJsVtdApi(
    new NodeJsProxyClient(startupSettings.ConnectInfo.Address, startupSettings.ConnectInfo.Port, false),
    new NodeJsProxyClient(startupSettings.ConnectInfo));
                //if (!string.IsNullOrEmpty(accessToken)) //TODO waiting on real token
                //    await api.Login(accessToken);
                //else 
                    await api.Authorize("gev", "123qweASD");
                if (api.IsAuthorized)
                    VtdApi.Initialize(api);
                return ApiCallResult.CreateSuccess(api.IsAuthorized);
            }
            catch (Exception ex)
            {
                return ApiCallResult.CreateError(ex.ToString());
            }

        }
    }
}
