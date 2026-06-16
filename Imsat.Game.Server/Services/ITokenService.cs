namespace Imsat.Game.Server.Services
{
    public interface ITokenService
    {
        public bool IsAllowed(string token);
    }
}
