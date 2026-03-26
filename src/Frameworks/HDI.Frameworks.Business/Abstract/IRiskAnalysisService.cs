using System;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Entity.Model;

namespace HDI.Frameworks.Business.Abstract
{
    public interface IRiskAnalysisService
    {
        Task<IDataResult<List<RiskAnalysis>>> GetAllAsync();
        Task<IDataResult<List<RiskAnalysis>>> GetByAgreementAsync(Guid agreementId);
        Task<IDataResult<RiskAnalysis>> GetAsync(GetDto model);
        Task<IDataResult<RiskAnalysis>> CalculateAsync(Guid businessTopicId);
    }
}

