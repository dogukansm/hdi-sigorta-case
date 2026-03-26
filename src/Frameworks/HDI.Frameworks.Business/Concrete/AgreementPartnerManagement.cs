using System;
using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Core.Utility.Results.Concrete;
using HDI.Frameworks.Entity.Model;
using HDI.Frameworks.Repository.Abstract;

namespace HDI.Frameworks.Business.Concrete
{
    public class AgreementPartnerManagement : IAgreementPartnerService
    {
        private readonly IAgreementPartnerRepository _agreementPartnerRepository;

        public AgreementPartnerManagement(IAgreementPartnerRepository agreementPartnerRepository)
        {
            _agreementPartnerRepository = agreementPartnerRepository;
        }

        public async Task<IDataResult<List<AgreementPartner>>> GetByAgreementAsync(Guid agreementId)
        {
            try
            {
                var list = await _agreementPartnerRepository.GetListAsync(x => x.AgreementId == agreementId);
                return new SuccessDataResult<List<AgreementPartner>>(list);
            }
            catch (Exception e) { return new ErrorDataResult<List<AgreementPartner>>(e.Message); }
        }

        public async Task<IResult> AddAsync(AgreementPartner model)
        {
            try
            {
                var exists = await _agreementPartnerRepository.AnyAsync(
                    x => x.AgreementId == model.AgreementId && x.PartnerId == model.PartnerId);
                if (exists)
                    return new ErrorResult("Bu iş ortağı zaten bu anlaşmaya ekli.");

                await _agreementPartnerRepository.AddAsync(model);
                return new SuccessResult(true, "İş ortağı anlaşmaya başarıyla eklendi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }

        public async Task<IResult> DeleteAsync(DeleteDto model)
        {
            try
            {
                var agreementPartner = await _agreementPartnerRepository.GetByIdAsync(model.Id);
                if (agreementPartner == null)
                    return new ErrorResult("Kayıt bulunamadı.");

                await _agreementPartnerRepository.DeleteAsync(agreementPartner);
                return new SuccessResult(true, "Kayıt başarıyla silindi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }
    }
}

