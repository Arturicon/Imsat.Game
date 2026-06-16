namespace Imsat.Game.Server.WebApi.Request_Response
{
    public class JoinGameResponse
    {        
        public bool IsSuccess { get; private set; }
        public string? Error { get; private set; }

        public static JoinGameResponse CreateSuccess() => new JoinGameResponse { IsSuccess = true };
        public static JoinGameResponse CreateWrong(string error) => new JoinGameResponse { IsSuccess = false,Error = error };
    }
}
