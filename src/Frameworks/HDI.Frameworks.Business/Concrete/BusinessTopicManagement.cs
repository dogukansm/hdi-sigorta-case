using System;
using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Core.Utility.Results.Concrete;
using HDI.Frameworks.Entity.Dto.BusinessTopic;
using HDI.Frameworks.Entity.Model;
using HDI.Frameworks.Repository.Abstract;

namespace HDI.Frameworks.Business.Concrete
{
    public class BusinessTopicManagement : IBusinessTopicService
    {
        private readonly IBusinessTopicRepository _businessTopicRepository;
        private readonly IPartnerRepository _partnerRepository;
        private readonly IRiskAnalysisService _riskAnalysisService;

        public BusinessTopicManagement(
            IBusinessTopicRepository businessTopicRepository,
            IPartnerRepository partnerRepository,
            IRiskAnalysisService riskAnalysisService)
        {
            _businessTopicRepository = businessTopicRepository;
            _partnerRepository = partnerRepository;
            _riskAnalysisService = riskAnalysisService;
        }

        public async Task<IDataResult<List<BusinessTopic>>> GetAllAsync()
        {
            try
            {
                var topics = await _businessTopicRepository.GetListAsync();
                return new SuccessDataResult<List<BusinessTopic>>(topics);
            }
            catch (Exception e) { return new ErrorDataResult<List<BusinessTopic>>(e.Message); }
        }

        public async Task<IDataResult<List<BusinessTopic>>> GetPagedAsync(int pageIndex, int pageSize)
        {
            try
            {
                var topics = await _businessTopicRepository.GetPagedListAsync(
                    pageIndex: pageIndex,
                    pageSize: pageSize);
                return new SuccessDataResult<List<BusinessTopic>>(topics);
            }
            catch (Exception e) { return new ErrorDataResult<List<BusinessTopic>>(e.Message); }
        }

        public async Task<IDataResult<BusinessTopic>> GetAsync(GetDto model)
        {
            try
            {
                var topic = await _businessTopicRepository.GetByIdAsync(model.Id);
                if (topic == null)
                    return new ErrorDataResult<BusinessTopic>("İş konusu bulunamadı.");

                return new SuccessDataResult<BusinessTopic>(topic);
            }
            catch (Exception e) { return new ErrorDataResult<BusinessTopic>(e.Message); }
        }

        public async Task<IDataResult<BusinessTopic>> ReceiveFromPartnerAsync(ReceiveBusinessTopicDto model)
        {
            try
            {
                var partner = await _partnerRepository.GetAsync(x => x.ApiKey == model.ApiKey);
                if (partner == null)
                    return new ErrorDataResult<BusinessTopic>("Geçersiz ApiKey.");

                if (!partner.Status)
                    return new ErrorDataResult<BusinessTopic>("İş ortağı aktif değil.");

                var topic = new BusinessTopic
                {
                    Title = model.Title,
                    Content = model.Content,
                    PartnerId = partner.Id,
                    AgreementId = model.AgreementId,
                    TenantId = partner.TenantId
                };

                await _businessTopicRepository.AddAsync(topic);

                await _riskAnalysisService.CalculateAsync(topic.Id);

                var updatedTopic = await _businessTopicRepository.GetByIdAsync(topic.Id);
                return new SuccessDataResult<BusinessTopic>(updatedTopic);
            }
            catch (Exception e) { return new ErrorDataResult<BusinessTopic>(e.Message); }
        }

        public async Task<IResult> DeleteAsync(DeleteDto model)
        {
            try
            {
                var topic = await _businessTopicRepository.GetByIdAsync(model.Id);
                if (topic == null)
                    return new ErrorResult("İş konusu bulunamadı.");

                await _businessTopicRepository.DeleteAsync(topic);
                return new SuccessResult(true, "İş konusu başarıyla silindi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }
    }
}

