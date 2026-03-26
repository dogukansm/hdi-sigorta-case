using System;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Entity.Dto.BusinessTopic;
using HDI.Frameworks.Entity.Model;

namespace HDI.Frameworks.Business.Abstract
{
    public interface IBusinessTopicService
    {
        Task<IDataResult<List<BusinessTopic>>> GetAllAsync();
        Task<IDataResult<List<BusinessTopic>>> GetPagedAsync(int pageIndex, int pageSize);
        Task<IDataResult<BusinessTopic>> GetAsync(GetDto model);
        Task<IDataResult<BusinessTopic>> ReceiveFromPartnerAsync(ReceiveBusinessTopicDto model);
        Task<IResult> DeleteAsync(DeleteDto model);
    }
}

