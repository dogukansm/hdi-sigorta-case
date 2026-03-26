using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Core.Dto;
using HDI.Frameworks.Core.Utility.Results.Abstract;
using HDI.Frameworks.Core.Utility.Results.Concrete;
using HDI.Frameworks.Entity.Dto.Agreement;
using HDI.Frameworks.Entity.Model;
using HDI.Frameworks.Repository.Abstract;

namespace HDI.Frameworks.Business.Concrete
{ 
    public class AgreementManagement : IAgreementService
    {
        private readonly IAgreementRepository _agreementRepository;

        public AgreementManagement(IAgreementRepository agreementRepository)
        {
            _agreementRepository = agreementRepository;
        }

        public async Task<IDataResult<List<Agreement>>> GetAllAsync()
        {
            try
            {
                var agreements = await _agreementRepository.GetListAsync();
                return new SuccessDataResult<List<Agreement>>(agreements);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<List<Agreement>>(e.Message);
            }
        }

        public async Task<IDataResult<List<Agreement>>> GetPagedAsync(int pageIndex, int pageSize)
        {
            try
            {
                var agreements = await _agreementRepository.GetPagedListAsync(
                    pageIndex: pageIndex,
                    pageSize: pageSize);
                return new SuccessDataResult<List<Agreement>>(agreements);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<List<Agreement>>(e.Message);
            }
        }

        public async Task<IDataResult<Agreement>> GetAsync(GetDto model)
        {
            try
            {
                var agreement = await _agreementRepository.GetByIdAsync(model.Id);
                if (agreement == null)
                    return new ErrorDataResult<Agreement>("Anlaşma bulunamadı.");

                return new SuccessDataResult<Agreement>(agreement);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<Agreement>(e.Message);
            }
        }

        public async Task<IResult> AddAsync(CreateAgreementDto model)
        {
            try
            {
                var agreement = new Agreement
                {
                    Name = model.Name,
                    Description = model.Description,
                    StartDate = model.StartDate,
                    EndDate = model.EndDate,
                    RiskThreshold = model.RiskThreshold,
                    TenantId = model.TenantId,
                    Status = true,
                    IsDeleted = false
                };

                await _agreementRepository.AddAsync(agreement);
                return new SuccessResult(true, "Anlaşma başarıyla eklendi.");
            }
            catch (Exception e)
            {
                return new ErrorResult(e.Message);
            }
        }

        public async Task<IResult> UpdateAsync(UpdateAgreementDto model)
        {
            try
            {
                var agreement = await _agreementRepository.GetByIdAsync(model.Id);
                if (agreement == null)
                    return new ErrorResult("Anlaşma bulunamadı.");

                if (!string.IsNullOrWhiteSpace(model.Name) && agreement.Name != model.Name)
                    agreement.Name = model.Name;

                if (!string.IsNullOrWhiteSpace(model.Description) && agreement.Description != model.Description)
                    agreement.Description = model.Description;

                if (model.RiskThreshold.HasValue && agreement.RiskThreshold != model.RiskThreshold)
                    agreement.RiskThreshold = model.RiskThreshold.Value;

                if (model.StartDate.HasValue && agreement.StartDate != model.StartDate)
                    agreement.StartDate = model.StartDate.Value;

                if (model.EndDate.HasValue && agreement.EndDate != model.EndDate)
                    agreement.EndDate = model.EndDate.Value;

                if (model.Status.HasValue && agreement.Status != model.Status)
                    agreement.Status = model.Status.Value;

                await _agreementRepository.UpdateAsync(agreement);
                return new SuccessResult(true, "Anlaşma başarıyla güncellendi.");
            }
            catch (Exception e)
            {
                return new ErrorResult(e.Message);
            }
        }

        public async Task<IResult> DeleteAsync(DeleteDto model)
        {
            try
            {
                var agreement = await _agreementRepository.GetByIdAsync(model.Id);
                if (agreement == null)
                    return new ErrorResult("Anlaşma bulunamadı.");

                await _agreementRepository.DeleteAsync(agreement);
                return new SuccessResult(true, "Anlaşma başarıyla silindi.");
            }
            catch (Exception e)
            {
                return new ErrorResult(e.Message);
            }
        }
    }
}