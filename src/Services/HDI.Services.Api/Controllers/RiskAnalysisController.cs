using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Core.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HDI.Services.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [ApiExplorerSettings(GroupName = "RiskAnalysis")]
    public class RiskAnalysisController : ControllerBase
    {
        private readonly IRiskAnalysisService _riskAnalysisService;

        public RiskAnalysisController(IRiskAnalysisService riskAnalysisService)
        {
            _riskAnalysisService = riskAnalysisService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _riskAnalysisService.GetAllAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("by-agreement/{agreementId}")]
        public async Task<IActionResult> GetByAgreement(Guid agreementId)
        {
            var result = await _riskAnalysisService.GetByAgreementAsync(agreementId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _riskAnalysisService.GetAsync(new GetDto { Id = id });
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost("calculate/{businessTopicId}")]
        public async Task<IActionResult> Calculate(Guid businessTopicId)
        {
            var result = await _riskAnalysisService.CalculateAsync(businessTopicId);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
