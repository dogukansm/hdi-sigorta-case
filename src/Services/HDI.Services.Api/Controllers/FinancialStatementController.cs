using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Entity.Dto.FinancialStatement;
using HDI.Frameworks.Entity.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HDI.Services.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [ApiExplorerSettings(GroupName = "FinancialStatement")]
    public class FinancialStatementController : ControllerBase
    {
        private readonly IFinancialStatementService _financialStatementService;

        public FinancialStatementController(IFinancialStatementService financialStatementService)
        {
            _financialStatementService = financialStatementService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _financialStatementService.GetAllAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("by-agreement/{agreementId}")]
        public async Task<IActionResult> GetByAgreement(Guid agreementId)
        {
            var result = await _financialStatementService.GetByAgreementAsync(agreementId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _financialStatementService.GetAsync(new GetDto { Id = id });
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] FinancialStatement model)
        {
            var result = await _financialStatementService.AddAsync(model);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateFinancialStatementDto model)
        {
            var result = await _financialStatementService.UpdateAsync(model);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _financialStatementService.DeleteAsync(new DeleteDto { Id = id });
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
