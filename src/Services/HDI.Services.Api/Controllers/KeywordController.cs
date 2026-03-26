using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Entity.Dto.Keyword;
using HDI.Frameworks.Entity.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HDI.Services.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [ApiExplorerSettings(GroupName = "Keyword")]
    public class KeywordController : ControllerBase
    {
        private readonly IKeywordService _keywordService;

        public KeywordController(IKeywordService keywordService)
        {
            _keywordService = keywordService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _keywordService.GetAllAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("by-agreement/{agreementId}")]
        public async Task<IActionResult> GetByAgreement(Guid agreementId)
        {
            var result = await _keywordService.GetByAgreementAsync(agreementId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _keywordService.GetAsync(new GetDto { Id = id });
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Keyword model)
        {
            var result = await _keywordService.AddAsync(model);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateKeywordDto model)
        {
            var result = await _keywordService.UpdateAsync(model);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _keywordService.DeleteAsync(new DeleteDto { Id = id });
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
