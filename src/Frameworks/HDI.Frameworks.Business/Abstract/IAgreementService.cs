using System;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Entity.Dto.Agreement;
using HDI.Frameworks.Entity.Model;

namespace HDI.Frameworks.Business.Abstract
{
    public interface IAgreementService
    {
        Task<IDataResult<List<Agreement>>> GetAllAsync();
        Task<IDataResult<List<Agreement>>> GetPagedAsync(int pageIndex, int pageSize);
        Task<IDataResult<Agreement>> GetAsync(GetDto model);
        Task<IResult> AddAsync(CreateAgreementDto model);
        Task<IResult> UpdateAsync(UpdateAgreementDto model);
        Task<IResult> DeleteAsync(DeleteDto model);
    }
}

