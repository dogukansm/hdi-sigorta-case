using System;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Entity.Dto.Partner;
using HDI.Frameworks.Entity.Model;

namespace HDI.Frameworks.Business.Abstract
{
    public interface IPartnerService
    {
        Task<IDataResult<List<Partner>>> GetAllAsync();
        Task<IDataResult<List<Partner>>> GetPagedAsync(int pageIndex, int pageSize);
        Task<IDataResult<Partner>> GetAsync(GetDto model);
        Task<IResult> AddAsync(CreatePartnerDto model);
        Task<IResult> UpdateAsync(UpdatePartnerDto model);
        Task<IResult> DeleteAsync(DeleteDto model);
    }
}

