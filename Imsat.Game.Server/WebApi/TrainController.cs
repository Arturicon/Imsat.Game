using Imsat.Game.DTO;
using Imsat.Game.DTO.DTos.Settings;
using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns;
using Imsat.Game.Model.Extensions;
using Imsat.Game.Model.ReportBuilders;
using Imsat.Game.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Security.Policy;
using System.Xml.Linq;

namespace Imsat.Game.Server.WebApi
{
    [Authorize]
    [ApiController()]
    [Route("api/[controller]")]
    public class TrainController : ControllerBase
    {
        private readonly ILogger<TrainController> _logger;
        

        public TrainController(ILogger<TrainController> logger)
        {
            _logger = logger;
          
        }
        private static T? ParseJson<T>(string? json, Func<T?> defaultValue)
        {
            if (null == json) return defaultValue();
            try { return JsonConvert.DeserializeObject<T>(json) ?? defaultValue(); }
            catch { return defaultValue(); }
        }
        [HttpGet("report/{id}")]
        public ActionResult<CalculateReportResponse> GetReport([FromRoute] string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return BadRequest();
            if (!_reports.TryGetValue(id, out var report)) return NotFound();
            if(report.Report != null || report.Error!=null) _reports.Remove(id);
            return report;
        }
        [HttpPost("[action]")]
        public async Task<ActionResult<CalculateReportResponse>> BeginCalculateReport(
            [FromForm] string? memberName,
            [FromForm][Required] IFormFile file,
            [FromForm] string? paramSettingsJson,
            [FromForm][Required] Phase phase,
            [FromForm][Required] int pageIndex,
            [FromForm] string? trainPatternsCatalogJson,
            [FromServices] BackgroundWorkerQueue worker)
        {
            var paramSettings = ParseJson(paramSettingsJson,()=>new ParamStandardSettings());
            var catalog = ParseJson<TrainPatternsCatalog>(trainPatternsCatalogJson, () => null);

            if (file == null) return BadRequest("no document");

            
            XDocument? xdoc = null;
            try
            {
                using var stream = file.OpenReadStream();
                var buffer = new byte[16 * 1024];
                using (var ms = new MemoryStream())
                {
                    int read;
                    while ((read = stream.Read(buffer, 0, buffer.Length)) > 0) ms.Write(buffer, 0, read);
                    ms.Seek(0, SeekOrigin.Begin);
                    xdoc = XDocument.Load(ms);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fail to get document body");
                return BadRequest(ex.Message);
            }
            if (null == xdoc) return BadRequest("xml data not found");

            var id = Guid.NewGuid().ToString().Replace("-", "");
            
            var member = Game.Model.Entities.Member.CreateVirtualMember(memberName, xdoc);
            
            worker.QueueBackgroundWorkItem( ct =>
            {
                var b = new ReportBuilder();                
                try
                {
                    var report = b.CreateReport(member, paramSettings, phase, pageIndex, catalog).ToMemberReportDto();
                    lock (_reports)
                    {
                        _reports[id].Error = null;
                        _reports[id].Report = report;
                    }
                       
                }
                catch (Exception e)
                {
                    lock (_reports)
                        _reports[id].Error = $"Не смогли создать отчет. Message{e.Message ?? "-no message-"}";
                }
            });
            
            lock(_reports)
                _reports[id] = new CalculateReportResponse() { Id = id };
            return StatusCode(StatusCodes.Status201Created, _reports[id]);
        }
        private static Dictionary<string, CalculateReportResponse> _reports = new Dictionary<string, CalculateReportResponse>();

    }
    public class CalculateReportResponse
    {
        public string? Id { get; set; }
        public string? Error { get; set; }
        public MemberReportDto? Report { get; set; }
    }    
}
