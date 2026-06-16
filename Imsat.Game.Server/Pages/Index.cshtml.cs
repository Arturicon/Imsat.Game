using Imsat.Game.Server.Model;
using Imsat.Game.Server.Model.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Imsat.Game.Server.Pages
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    //[Authorize(Roles = "User, Admin")]
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public string? Token { get; set; }


        public IActionResult OnGet([FromQuery] string? token)
        {
            Token = TokenPolicy.GetFrontendApiToken(token, HttpContext); 
            return Page();
        }
    }
}
