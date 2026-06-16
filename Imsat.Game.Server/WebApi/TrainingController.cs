using Imsat.Game.DTO.DTos;
using Imsat.Game.Server.Model;
using Imsat.Game.Server.Model.DbContexts;
using Imsat.Game.Server.Model.Entities;
using Imsat.Game.Server.WebApi.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Printing;
using System.Net.Mime;

namespace Imsat.Game.Server.WebApi
{
    [Authorize()]
    [ApiController()]
    [Route("api/[controller]")]
    public class TrainingController : ControllerBase
    {
        private readonly TrainingDbContext _dbContext;

        public TrainingController(TrainingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        
        [Authorize(Roles = "Admin, SAdmin")]
        [HttpGet("[action]")]
        public ActionResult CheckRole()
        {
            return Ok();
        }


  
        [HttpGet("[action]")]
        public IEnumerable<TrainingTemplateDto> TemplatesInfo([FromQuery] TrainingTemplatesRequestDto request)
        {
            var result = _dbContext.Templates
                .Where(x => request.Phase == null || request.Phase == x.Phase)
                .OrderByDescending(x => x.CreatingTime)
                .Select(x => new TrainingTemplateDto(x.Id, x.Name, x.CreatingTime, x.Description, x.Phase))
                .ToArray();

            //нельзя делать в одно выражение, потому что следущие функции не могут транслироваться в sql
            var paginationResult = result
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize);
            return paginationResult;
        }


        [HttpGet("[action]")]
        public async Task<ActionResult> GetFile([FromQuery] int id)
        {
            var template = await _dbContext.Templates.FirstOrDefaultAsync(x => x.Id == id);
            if (template is null)
                return NotFound();
            var data = await _dbContext.GetBigDataAsByteAsync(template.Oid);
            var name = Uri.EscapeDataString(template.Name);
            return File(data, "application/octet-stream", $"{name}.udx");
        }


        [Authorize(Roles = "Admin, SAdmin")]
        [HttpPost("[action]")]
        public async Task<ActionResult> CreateTemplate([FromForm] TemplateCreateRequestDto createRequest)
        {
            if (await _dbContext.Templates.AnyAsync(x => x.Name == Path.GetFileNameWithoutExtension(createRequest.File.FileName)))
            {
                return BadRequest("Шаблон с таким именем уже существует");
            }
            using var ms = new MemoryStream();
            await createRequest.File.CopyToAsync(ms);
            var oid = await _dbContext.CreateBigDataAsync(ms.ToArray());
            await _dbContext.AddAsync(new TrainingTemplate
            {
                CreatingTime = DateTime.UtcNow,
                Description = createRequest.Description,
                Oid = oid,
                Phase = createRequest.Phase,
                Name = Path.GetFileNameWithoutExtension(createRequest.File.FileName)
            });
            await _dbContext.SaveChangesAsync();
            return Ok();
        }


        [Authorize(Roles = "Admin, SAdmin")]
        [HttpPost("[action]")]
        public async Task<ActionResult> DeleteTemplate([FromBody] int id)
        {
            var template = await _dbContext.Templates.FindAsync(id);
            if (template == null)
                return BadRequest("Шаблон с таким именем не найден");
            _dbContext.Remove(template);
            await _dbContext.SaveChangesAsync();
            return Ok();
        }

        //[HttpGet("[action]")]
        //public async Task<ActionResult<TrainingTemplateDto>> GetTemplate([FromQuery] int id)
        //{
        //    var template = await _dbContext.Templates.Include(x => x.File).FirstOrDefaultAsync(x => x.Id == id);
        //    if (template is null)
        //        return NotFound();

        //    FileDto? fileDto = null;
        //    if (template.File != null)
        //    {
        //        var data = await _dbContext.GetBigDataAsByteAsync(template.File.Oid);
        //        fileDto = new FileDto(template.File.Id, template.File.FileName, template.File.FileExt, template.File.Length);
        //    }

        //    return Ok(new TrainingTemplateDto(template.Id, template.Name, template.CreatingTime, template.Description, template.Phase));
        //}
    }
}
