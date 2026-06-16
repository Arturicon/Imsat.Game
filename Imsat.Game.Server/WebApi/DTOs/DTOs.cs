using Imsat.Game.DTO;
using Newtonsoft.Json;


namespace Imsat.Game.Server.WebApi.DTOs
{
    public record CreateGameRequestDto(
        string Name,
        Phase Phase,
        string OwnerId,
        IFormFile File,
        string MembersJson)
    {
        public IEnumerable<GameMemberDto> Members => JsonConvert.DeserializeObject<IEnumerable<GameMemberDto>>(MembersJson) ?? new GameMemberDto[0];
    }


    public record GameInfoDto(int Id, string Name, DateTime? CreationTime, bool Archive);
    public record GameDto(int Id, string Name, Phase Phase, bool Active, DateTime? CreationTime, IEnumerable<GameMemberDto> Members, FileDto? Template, bool Archive);
    public record GameMemberDto(
        string Name,
        ShortUser User,
        FileDto? File)
    {
        [JsonProperty("id")] public int? Id { get; set; }
    }
    public record ShortUser(
        [JsonProperty("userId")] string UserId,
        [JsonProperty("userName")] string Username);
    public record FileDto(Guid Id, string MinioId, string Name, string? Type)
    {
        public static FileDto Empty => new FileDto(default, default, default, default);
    };
    public record UserVsGameDto(int GameId, string UserId);

    public record SaveFileRequest(int Id, IFormFile File);
}
