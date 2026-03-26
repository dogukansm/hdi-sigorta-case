using System;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Entity.Dto.Forecast;
using HDI.Frameworks.Entity.Model;

namespace HDI.Frameworks.Business.Abstract
{
    public interface IForecastAuditService
    {
        Task<IDataResult<ForecastAudit>> GetByForecastAsync(Guid forecastId);
        Task<IResult> AuditAsync(AuditForecastDto model);
    }
}

