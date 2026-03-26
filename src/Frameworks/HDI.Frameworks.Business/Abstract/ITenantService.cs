using System;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Entity.Dto.Tenant;
using HDI.Frameworks.Entity.Model;

namespace HDI.Frameworks.Business.Abstract
{
    public interface ITenantService
    {
        Task<IDataResult<List<Tenant>>> GetAllAsync();
        Task<IDataResult<Tenant>> GetAsync(GetDto model);
        Task<IResult> AddAsync(Tenant model);
        Task<IResult> UpdateAsync(UpdateTenantDto model);
        Task<IResult> DeleteAsync(DeleteDto model);
    }
}

