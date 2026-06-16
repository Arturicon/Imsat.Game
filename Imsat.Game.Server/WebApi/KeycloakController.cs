using Imsat.Game.DTO.Api;
using Imsat.Game.Keycloak;
using Imsat.Game.Server.Model.DbContexts;
using Imsat.Web.Keycloak;
using KeyCloak;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Configuration;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;

namespace Imsat.Game.Server.WebApi
{
    [ApiController()]
    [Route("api/[controller]")]
    public class KeycloakController : ControllerBase
    {
        private readonly ILogger<KeycloakController> _logger;
        private readonly KeycloakConfiguration _keycloakConfig;
        private readonly ProjectKeycloakApi _keycloakApi;
        //private readonly KeycloakApi _keycloakApi;
        public KeycloakController(
            ILogger<KeycloakController> logger,
            KeycloakSettings keycloakSettings,
            KeycloakConfiguration keycloakConfig,
            ProjectKeycloakApi keycloakApi)
        {
            _logger = logger;
            _keycloakConfig = keycloakConfig;
            _keycloakApi = keycloakApi;
            //_keycloakApi = new KeycloakApi(new HttpClient(), KeycloakSettings);
        }


        [Authorize]
        [HttpGet("get-group-users")]
        public async Task<ActionResult<IEnumerable<UserDto>?>> GetGroupUsers()
        {
            var users =await _keycloakApi.GetGroupUsers("ЦНИИ \"Подвал\"");
            return Ok(users);   

            //var token = HttpContext.Request.Headers["Authorization"].First();
            //var response = await _keycloakApi.GetGroupUsers(id, token);
            //if (!response.IsSuccess)
            //    throw new Exception(response.ErrorMessage);

            //return Ok(response.Value);

            throw new NotImplementedException();
        }



        [Authorize]
        [HttpGet("get-group")]
        public async Task<ActionResult<ShortGroupDescriptionDto?>> GetGroup()
        {
            //var token = HttpContext.Request.Headers["Authorization"].First();
            //var response = await _keycloakApi.GetGroup(token);
            //if (!response.IsSuccess)
            //    throw new Exception(response.ErrorMessage);
            //return response.Value;

            throw new NotImplementedException();
        }

        [HttpGet("ping")]
        public async Task Ping()
        {
            //var token = HttpContext.Request.Headers["Authorization"].First();
            //var response = await _keycloakApi.GetGroup(token);
            //if (!response.IsSuccess)
            //    throw new Exception(response.ErrorMessage);
            //return response.Value;

            throw new NotImplementedException();
        }
    }
}
