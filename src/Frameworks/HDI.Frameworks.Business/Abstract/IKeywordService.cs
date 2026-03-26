using System;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Entity.Dto.Keyword;
using HDI.Frameworks.Entity.Model;

namespace HDI.Frameworks.Business.Abstract
{
    public interface IKeywordService
    {
        Task<IDataResult<List<Keyword>>> GetAllAsync();
        Task<IDataResult<List<Keyword>>> GetByAgreementAsync(Guid agreementId);
        Task<IDataResult<Keyword>> GetAsync(GetDto model);
        Task<IResult> AddAsync(Keyword model);
        Task<IResult> UpdateAsync(UpdateKeywordDto model);
        Task<IResult> DeleteAsync(DeleteDto model);
    }
}

