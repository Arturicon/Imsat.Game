using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos.Settings;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;

namespace Imsat.Game.Server.WebApi.DTOs
{
    public record class CreateGameSessionRequest(IEnumerable<int> PageIds);
    public record class CreateGameSessionRequest2(int GameId);
    public record class LoadSettingsDto(string JsonString);
  
}
