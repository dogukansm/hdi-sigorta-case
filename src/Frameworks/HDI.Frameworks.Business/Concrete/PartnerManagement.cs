using System;
using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Core.Utility.Results.Concrete;
using HDI.Frameworks.Entity.Dto.Keyword;
using HDI.Frameworks.Entity.Dto.Partner;
using HDI.Frameworks.Entity.Enum;
using HDI.Frameworks.Entity.Model;
using HDI.Frameworks.Repository.Abstract;

namespace HDI.Frameworks.Business.Concrete
{
    public class PartnerManagement : IPartnerService
    {
        private readonly IPartnerRepository _partnerRepository;

        public PartnerManagement(IPartnerRepository partnerRepository)
        {
            _partnerRepository = partnerRepository;
        }

        public async Task<IDataResult<List<Partner>>> GetAllAsync()
        {
            try
            {
                var partners = await _partnerRepository.GetListAsync();
                return new SuccessDataResult<List<Partner>>(partners);
            }
            catch (Exception e) { return new ErrorDataResult<List<Partner>>(e.Message); }
        }

        public async Task<IDataResult<List<Partner>>> GetPagedAsync(int pageIndex, int pageSize)
        {
            try
            {
                var partners = await _partnerRepository.GetPagedListAsync(pageIndex: pageIndex, pageSize: pageSize);
                return new SuccessDataResult<List<Partner>>(partners);
            }
            catch (Exception e) { return new ErrorDataResult<List<Partner>>(e.Message); }
        }

        public async Task<IDataResult<Partner>> GetAsync(GetDto model)
        {
            try
            {
                var partner = await _partnerRepository.GetByIdAsync(model.Id);
                if (partner == null) return new ErrorDataResult<Partner>("İş ortağı bulunamadı.");
                return new SuccessDataResult<Partner>(partner);
            }
            catch (Exception e) { return new ErrorDataResult<Partner>(e.Message); }
        }

        public async Task<IResult> AddAsync(CreatePartnerDto model)
        {
            try
            {
                var partner = new Partner
                {
                    Name = model.Name,
                    Code = model.Code,
                    ContactEmail = model.ContactEmail,
                    TenantId = model.TenantId,
                    Status = true,
                    IsDeleted = false
                };

                await _partnerRepository.AddAsync(partner);
                return new SuccessResult(true, "İş ortağı başarıyla eklendi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }

        public async Task<IResult> UpdateAsync(UpdatePartnerDto model)
        {
            try
            {
                var partner = await _partnerRepository.GetByIdAsync(model.Id);
                if (partner == null) return new ErrorResult("İş ortağı bulunamadı.");

                if (!string.IsNullOrWhiteSpace(model.Name) && partner.Name != model.Name)
                    partner.Name = model.Name;
                if (!string.IsNullOrWhiteSpace(model.ContactEmail) && partner.ContactEmail != model.ContactEmail)
                    partner.ContactEmail = model.ContactEmail;
                if (model.Status.HasValue && partner.Status != model.Status)
                    partner.Status = model.Status.Value;

                await _partnerRepository.UpdateAsync(partner);
                return new SuccessResult(true, "İş ortağı başarıyla güncellendi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }

        public async Task<IResult> DeleteAsync(DeleteDto model)
        {
            try
            {
                var partner = await _partnerRepository.GetByIdAsync(model.Id);
                if (partner == null) return new ErrorResult("İş ortağı bulunamadı.");
                await _partnerRepository.DeleteAsync(partner);
                return new SuccessResult(true, "İş ortağı başarıyla silindi.");
            }
            catch (Exception e) { return new ErrorResult(e.Message); }
        }
    } 
}

