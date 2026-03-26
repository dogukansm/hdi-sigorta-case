using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Entity.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HDI.Services.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [ApiExplorerSettings(GroupName = "AgreementPartner")]
    public class AgreementPartnerController : ControllerBase
    {
        private readonly IAgreementPartnerService _agreementPartnerService;

        public AgreementPartnerController(IAgreementPartnerService agreementPartnerService)
        {
            _agreementPartnerService = agreementPartnerService;
        }

        [HttpGet("{agreementId}")]
        public async Task<IActionResult> GetByAgreement(Guid agreementId)
        {
            var result = await _agreementPartnerService.GetByAgreementAsync(agreementId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AgreementPartner model)
        {
            var result = await _agreementPartnerService.AddAsync(model);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _agreementPartnerService.DeleteAsync(new DeleteDto { Id = id });
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
