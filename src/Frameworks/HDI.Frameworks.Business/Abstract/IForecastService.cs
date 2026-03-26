using System;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Entity.Dto.Forecast;
using HDI.Frameworks.Entity.Model;

namespace HDI.Frameworks.Business.Abstract
{
    public interface IForecastService
    {
        Task<IDataResult<List<Forecast>>> GetByStatementAsync(Guid statementId);
        Task<IDataResult<Forecast>> GetAsync(GetDto model);
        Task<IResult> AddAsync(Forecast model);
        Task<IResult> UpdateAsync(UpdateForecastDto model);
        Task<IResult> DeleteAsync(DeleteDto model);
    }
}

