using Imsat.Game.DTO.DTos;
using Imsat.Game.Model;
using Imsat.Vtd.NodeJsNative.Stuff;


namespace Imsat.Game.Server.Services
{
    public class JoinMemberService
    {
        private readonly GameModel _gameModel;
        private readonly Dictionary<Guid, (string name, int gameId)> _joinTokens = new Dictionary<Guid, (string, int)>();

        public JoinMemberService(GameModel gameModel)
        {
            _gameModel = gameModel;
            _gameModel.DeletedSessionEvent += DeleteSessionMembers;
        }

        private void DeleteSessionMembers(int id)
        {
            var list = new List<Guid>();
            foreach (var token in _joinTokens)
            {
                if (token.Value.gameId == id)
                    list.Add(token.Key);
            }
            foreach (var token in list)
                _joinTokens.Remove(token);
        }


        public async Task<ApiCallResult<Guid>> JoinMember(string name, int gameId)
        {
            var gameSession = _gameModel.GameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null)
                return ApiCallResult.CreateError<Guid>($"Игра с id {gameId} не найдена");

            var reqiredMember = gameSession.Members.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
            if (reqiredMember == null)
                return ApiCallResult.CreateError<Guid>($"Игрок {name} не найден");

            if (CheckJoinMember(name, gameId))
                return ApiCallResult.CreateError<Guid>($"Игрок {name} уже был подключен");

            var joinKey = Guid.NewGuid();
            JoinMember(name, gameId, joinKey);
            return ApiCallResult.CreateSuccess(joinKey);
        }
        public async Task<ApiCallResult> MemberLeaveGame(string name, int gameId)
        {
            var gameSession = _gameModel.GameSessions.FirstOrDefault(x => x.Id == gameId);
            if (gameSession == null) return ApiCallResult.CreateError<Guid>($"Игра с id {gameId} не найдена");

            var reqiredMember = gameSession.Members.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
            if (reqiredMember == null)
                return ApiCallResult.CreateError<Guid>($"Игрок {name} не найден");

            if (DisconnectMember(name))
            {
                return ApiCallResult.CreateSuccess();
            }
            return ApiCallResult.CreateError<Guid>($"Игрок {name} не был ранее подключен");
        }
        public async Task<ApiCallResult<GamePlayStatus>> GetGameStatus(Guid joinKey)
        {
            if(_joinTokens.ContainsKey(joinKey))
            {
                var member = _joinTokens[joinKey];
                var game = _gameModel.GameSessions.FirstOrDefault(x => x.Id == member.gameId);
                if(game != null)
                {
                    var status = new GamePlayStatus
                    {
                        State = game.GamePlayState,
                        BeginUtc = game.TimeStartUtc,
                        Duration = game.ServerGameTimer.Duration,
                        Elapsed = game.ServerGameTimer.TimeElapsed,
                        Countdown = game.ServerGameTimer.TimeLeft
                    };
                    return ApiCallResult.CreateSuccess(status);
                }
            }
            return ApiCallResult.CreateError<GamePlayStatus>("Ключ недействителен");
        }

        private bool CheckJoinMember(string name, int id)
        {
            foreach (var token in _joinTokens)
            {
                if(token.Value == (name, id))
                    return true;
            }
            return false;
        }
        private void JoinMember(string name, int id, Guid token)
        {
            _joinTokens.Add(token, (name, id));
        }
        private bool DisconnectMember(string name)
        {
            Guid? pair = null;
            foreach (var token in _joinTokens)
            {
                if (token.Value.name == name)
                {
                    pair = token.Key;
                    break;
                }
            }
            if(pair != null)
            {
                _joinTokens.Remove(pair.Value);
                return true;
            }
            return false;
        }
    }
}
