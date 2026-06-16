namespace Imsat.Game.Server.Model.Entities
{
    public class UserModel
    {
        //public Guid Id { get; set; }
        public string Username { get; set; } = "";
        public string Id { get; set; } = ""; //как в кейклок
        public string Email { get; set; } = "";
        public IEnumerable<GameMember>? Members { get; set; }

    }
}
