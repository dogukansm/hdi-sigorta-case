using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Entity.Dto.Forecast;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HDI.Services.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [ApiExplorerSettings(GroupName = "ForecastAudit")]
    public class ForecastAuditController : ControllerBase
    {
        private readonly IForecastAuditService _forecastAuditService;

        public ForecastAuditController(IForecastAuditService forecastAuditService)
        {
            _forecastAuditService = forecastAuditService;
        }

        [HttpGet("by-forecast/{forecastId}")]
        public async Task<IActionResult> GetByForecast(Guid forecastId)
        {
            var result = await _forecastAuditService.GetByForecastAsync(forecastId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("audit")]
        public async Task<IActionResult> Audit([FromBody] AuditForecastDto model)
        {
            var result = await _forecastAuditService.AuditAsync(model);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
