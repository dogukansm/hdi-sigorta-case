using System;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Entity.Model;

namespace HDI.Frameworks.Business.Abstract
{
    public interface IAgreementPartnerService
    {
        Task<IDataResult<List<AgreementPartner>>> GetByAgreementAsync(Guid agreementId);
        Task<IResult> AddAsync(AgreementPartner model);
        Task<IResult> DeleteAsync(DeleteDto model);
    }
}

