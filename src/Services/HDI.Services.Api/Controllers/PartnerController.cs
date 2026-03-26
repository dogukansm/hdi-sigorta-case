using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Entity.Dto.Partner;
using HDI.Frameworks.Entity.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HDI.Services.Api.Controllers
{
    [ApiController]
    [Route("api/partner")]
    [Authorize]
    [ApiExplorerSettings(GroupName = "Partner")]
    public class PartnerController : ControllerBase
    {
        private readonly IPartnerService _partnerService;

        public PartnerController(IPartnerService partnerService)
        {
            _partnerService = partnerService;
        }

        [HttpGet("ping")]
        [AllowAnonymous]
        public IActionResult Ping() => Ok("Partner API is alive at " + DateTime.Now);

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _partnerService.GetAllAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] int pageIndex = 0, [FromQuery] int pageSize = 20)
        {
            var result = await _partnerService.GetPagedAsync(pageIndex, pageSize);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _partnerService.GetAsync(new GetDto { Id = id });
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreatePartnerDto model)
        {
            var result = await _partnerService.AddAsync(model);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdatePartnerDto model)
        {
            var result = await _partnerService.UpdateAsync(model);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _partnerService.DeleteAsync(new DeleteDto { Id = id });
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
