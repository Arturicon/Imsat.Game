using Imsat.Game.Server.Model.Entities;
using Imsat.Game.Server.WebApi.DTOs;
using Imsat.Web.Keycloak;
using Mapster;
using MapsterMapper;

namespace Imsat.Game.Server.Model
{
    public class RegisterMapper : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<UserModel, ShortUser>().Map(x => x.UserId, y => y.Id).MapToConstructor(true);
            config.NewConfig<ShortUser, UserModel>().Map(x => x.Id, y => y.UserId);

            config.NewConfig<FileModel, FileDto>()
                .Map(x => x.Type, y => "application/octet-stream")
                .MapToConstructor(true);



            config.NewConfig<GameMember, GameMemberDto>().MapToConstructor(true);
            config.NewConfig<GamePlan, GameDto>().MapToConstructor(true);
            config.NewConfig<GamePlan, GameInfoDto>().MapToConstructor(true);

            //не уверен что обратные маппинг нужен если все свойства совпадают, возможно он работате по умолчанию
            config.NewConfig<GameMemberDto, GameMember>();
            config.NewConfig<GameDto, GamePlan>();
        }
    }


}
