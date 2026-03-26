using System;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Entity.Dto.FinancialStatement;
using HDI.Frameworks.Entity.Model;

namespace HDI.Frameworks.Business.Abstract
{
    public interface IFinancialStatementService
    {
        Task<IDataResult<List<FinancialStatement>>> GetAllAsync();
        Task<IDataResult<List<FinancialStatement>>> GetByAgreementAsync(Guid agreementId);
        Task<IDataResult<FinancialStatement>> GetAsync(GetDto model);
        Task<IResult> AddAsync(FinancialStatement model);
        Task<IResult> UpdateAsync(UpdateFinancialStatementDto model);
        Task<IResult> DeleteAsync(DeleteDto model);
    }
}

